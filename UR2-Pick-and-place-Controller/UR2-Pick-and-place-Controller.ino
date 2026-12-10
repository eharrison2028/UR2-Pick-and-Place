#include <Servo.h>
#include <math.h>
Servo verticalActuator;

#define EN_PIN_Linear 38
#define EN_PIN_Rot 39

#define STEP_PIN_Linear 3
#define DIR_PIN_Linear 4
#define STEP_PIN_Rot 5
#define DIR_PIN_Rot 6
#define SERVO 7

const uint32_t MAX_LINEAR_SEEK = 53100;
const uint32_t MAX_ROTATION_SEEK = 30000;
const uint32_t CW_TAKEUP_PULSES = 7200;
const float LINEAR_TRIM_MM = 20.0f;

bool goHome();
const bool ROT_LEFT  = false;  // D6 LOW
const bool ROT_RIGHT = true;   // D6 HIGH
const bool LIN_IN    = false;  // D4 LOW
const bool LIN_OUT   = true;   // D4 HIGH

const float SLIDE_HOME_MM = 80.0f;
const float SIDE_OFFSET_MM = 56.0f;
const float MAX_RADIUS_MM = 450.0f;  

const int led_pin = 15;
const int kill_switch = 2;
const int elecmag_pin = 13;
const int limit_sw_r = 16;
const int limit_sw_l = 17;
const int limit_sw_lin = 18;

const float screwLeadMM = 8.0;
const int stepsPerMM = 200;

const float pulsesPerDegree = 8.0f / 0.067f;
const float homeTheta = 0;
const float homeRadius = 109; //mm
long currentRadialPulses = 0;
long currentThetaPulses = 0;
bool homed = false;
const float homeThetaPulses = homeTheta * pulsesPerDegree;

float servoPickupAngle = 135;
float servoCarryAngle = 30;
float servoDropAngle = 90;
int countOfTriangles;
int countOfSquares;

unsigned long lastChange;
bool ledOn = true;
bool kill_circuit = false;
int current_angle = 90;
int target_angle = 90;
int desired_angle = 0;
bool direction = false;
bool stopped = false;
char line[48];
byte len = 0;
bool toolong = false;
char bin;
int x, y, a, xgrip, ygrip;
float theta, r;
bool pickActive;
int ledChanges;
void handleCommand(bool buttonPressed);
const float carriageAtHome = 80.0f;
const float carriageOffset = 56.0f;
const float maxRadius = 350.0f;
const float maxThetaDeg = 270.0;
const uint16_t halfPeriodUs = 5;

bool lastRotRight = false;

bool pressed(byte pin)
{
  return digitalRead(pin) == LOW;
}

bool pulseAxis(byte step, byte dir, byte en, bool positive,uint32_t budget, int duration, byte limitPin,bool seekSwitch, bool requireLinearHome)
{
  digitalWrite(dir, positive ? HIGH : LOW);
  digitalWrite(en, LOW);

  for (uint32_t sent = 0; ; sent++)
  {
    if (pressed(kill_switch))
    {
      stopped = true;
      return false;
    }

    if (requireLinearHome && !pressed(limit_sw_lin))
    {
      Serial.println("Rotation blocked: carriage is not docked.");
      return false;
    }
    
    if (limitPin != 0 && pressed(limitPin))
      return seekSwitch || sent == budget;
    
    if (sent == budget)
    {
      if (seekSwitch)
      {
        Serial.print("HOME: pulse budget exhausted. STEP pin = ");
        Serial.print(step);
        Serial.print(", pulses sent=");
        Serial.println(sent);
      }
      return !seekSwitch;
    }
    
    if (step == STEP_PIN_Linear && (pressed(limit_sw_l) || pressed(limit_sw_r)))
    {
      Serial.println("Linear motion blocked: base is at a rotation limit.");
      return false;
    }

    digitalWrite(step, HIGH);
    delayMicroseconds(duration);
    digitalWrite(step, LOW);
    delayMicroseconds(duration);
  }
}

bool pulseRotMotor(uint32_t count, int duration, bool right, bool seekSwitch)
{
  return pulseAxis(STEP_PIN_Rot, DIR_PIN_Rot, EN_PIN_Rot,right, count, duration,right ? limit_sw_r : limit_sw_l, seekSwitch, true);
}

bool pulseLinMotor(uint32_t count, int duration, bool outward, bool seekSwitch)
{
    return pulseAxis(STEP_PIN_Linear, DIR_PIN_Linear, EN_PIN_Linear,outward, count, duration,outward ? 0 : limit_sw_lin, seekSwitch, false);
}

long convertRtoPulses(float slideMm)
{
  float travelMm = slideMm - SLIDE_HOME_MM - LINEAR_TRIM_MM;
  if (travelMm < 0.0f)
    travelMm = 0.0f;
  return (lround(travelMm * stepsPerMM));
}

long convertThetaToPulses(float theta)
{
  return(lround(theta * pulsesPerDegree));
}

bool xyToTargets(float xMm, float yMm, long &linearTarget, long &rotationTarget)
{
  float radiusSq = xMm * xMm + yMm * yMm;
  float minRadiusSq = SLIDE_HOME_MM * SLIDE_HOME_MM + SIDE_OFFSET_MM * SIDE_OFFSET_MM;

  if (radiusSq < minRadiusSq || radiusSq > MAX_RADIUS_MM * MAX_RADIUS_MM)
    return false;

  float slideMm = sqrt(radiusSq - SIDE_OFFSET_MM * SIDE_OFFSET_MM);
  float thetaDeg = atan2(SIDE_OFFSET_MM * xMm + slideMm * yMm, SIDE_OFFSET_MM * yMm - slideMm * xMm)* (180.0f / PI);

  if (fabs(thetaDeg + 180.0f) < 0.001f)
    thetaDeg = 180.0f;
  if (thetaDeg < -0.001f || thetaDeg > 180.0f)
    return false;
  if (thetaDeg < 0.0f)
    thetaDeg = 0.0f;

  linearTarget = convertRtoPulses(slideMm);
  rotationTarget = convertThetaToPulses(thetaDeg);
  return true;
}

bool moveGripperxy(long linearTarget, long rotationTarget)
{
  long rotationDelta = rotationTarget - currentThetaPulses;
  if (rotationDelta != 0)
  {
    bool right = rotationDelta > 0;
    uint32_t count = (uint32_t)(right ? rotationDelta : -rotationDelta);
    if (right && currentThetaPulses == 0 && pressed(limit_sw_l))
    {
      count+=CW_TAKEUP_PULSES;
    }
    
    if (!pulseRotMotor(count, 500, right, false))
      return false;

    currentThetaPulses = rotationTarget;
  }

  long linearDelta = linearTarget - currentRadialPulses;
  if (linearDelta != 0)
  {
    bool outward = linearDelta > 0;
    uint32_t count = (uint32_t)(outward ? linearDelta : -linearDelta);

    if (!pulseLinMotor(count, 500, outward, linearTarget == 0))
      return false;

    currentRadialPulses = linearTarget;
  }

  return true;
}

void pickupItem(char itemType)
{
  if (current_angle < servoPickupAngle)
  {
    for (int angle = current_angle; angle < servoPickupAngle; angle++)
    {
      verticalActuator.write(angle);
      delay(50);
    }
  }
  else
  {
    for (int angle = current_angle; angle > servoPickupAngle; angle--)
    {
      verticalActuator.write(angle);
      delay(50);
    }
  }
  current_angle = servoPickupAngle;
  Serial.println("PICKING UP...");
  lastChange = millis();
  digitalWrite(elecmag_pin, HIGH);
  Serial.println("ELECTROMAGNET ON...");
  lastChange = millis();
  Serial.println("RAISING ITEM...");
  if (current_angle < servoCarryAngle)
  {
    for (int angle = current_angle; angle < servoCarryAngle; angle++)
    {
      verticalActuator.write(angle);
      delay(50);
    }
  }
  else
  {
    for (int angle = current_angle; angle > servoCarryAngle; angle--)
    {
      verticalActuator.write(angle);
      delay(50);
    }
  }
  lastChange = millis();
  current_angle = servoCarryAngle;
}

void placeItem(char itemType)
{
  float dropAngle;
  Serial.println("LOWERING GRIPPER...");
  if (itemType == 's')
  {
    dropAngle = servoDropAngle + (countOfSquares * 1.5);
    countOfSquares++;
  }
  else if (itemType == 't')
  {
    dropAngle = servoDropAngle + (countOfTriangles * 1.5);
    countOfTriangles++;
  }
  if (dropAngle < current_angle)
  {
    for (int angle = current_angle; angle > dropAngle; angle--)
    {
      verticalActuator.write(angle);
    }
  }
  else
  {
    for (int angle = current_angle; angle < dropAngle; angle++)
    {
      verticalActuator.write(angle);
    }
  }
  delay(300);
  Serial.println("RELEASING ELECTROMAGNET...");
  digitalWrite(elecmag_pin, LOW);
  Serial.println("ITEM RELEASED...");
}

bool goToSquareStack()
{
  if (!pulseLinMotor(MAX_LINEAR_SEEK, 1000, LIN_IN, true))
    return false;

  currentRadialPulses = 0;
  return pulseRotMotor(MAX_ROTATION_SEEK, 1000, ROT_RIGHT, true);
}

bool goToTriangleStack()
{
  return goHome();
}

bool goHome()
{
  homed = false;
   if (!pulseLinMotor(MAX_LINEAR_SEEK, 500, LIN_IN, true))
    return false;

  currentRadialPulses = 0;

  if (!pulseRotMotor(MAX_ROTATION_SEEK, 500, ROT_LEFT, true))
    return false;

  currentThetaPulses = 0;
  homed = true;
  return true;
}

void setup() {
  // put your setup code here, to run once:
  Serial.begin(9600);

  pinMode(limit_sw_r, INPUT_PULLUP);
  pinMode(limit_sw_l, INPUT_PULLUP);
  pinMode(limit_sw_lin, INPUT_PULLUP);
  pinMode(led_pin, OUTPUT); //adapted from UR2 CS Lab 04
  pinMode(kill_switch, INPUT_PULLUP);
  digitalWrite(led_pin, LOW);
  pinMode(elecmag_pin, OUTPUT);
  digitalWrite(elecmag_pin, LOW);
  lastChange = millis();
  verticalActuator.attach(SERVO);
  current_angle = target_angle = servoCarryAngle;
  verticalActuator.write(current_angle);
  
  digitalWrite(EN_PIN_Linear, HIGH);
  digitalWrite(EN_PIN_Rot, HIGH);
  pinMode(EN_PIN_Linear, OUTPUT);
  pinMode(EN_PIN_Rot, OUTPUT);

  pinMode(STEP_PIN_Linear, OUTPUT);
  pinMode(STEP_PIN_Rot, OUTPUT);
  pinMode(DIR_PIN_Linear, OUTPUT);
  pinMode(DIR_PIN_Rot, OUTPUT);

  digitalWrite(STEP_PIN_Linear, LOW);
  digitalWrite(STEP_PIN_Rot, LOW);
  digitalWrite(DIR_PIN_Linear, LOW);
  digitalWrite(DIR_PIN_Rot, LOW);

  Serial.println("READY");
}

void loop() {
  bool buttonPressed = (digitalRead(kill_switch) == LOW); //adapted from UR2 CS Lab 04
  unsigned long now = millis();
  if (buttonPressed && !stopped)
  {
    stopped = true;
    digitalWrite(led_pin, HIGH);
    if (pickActive || current_angle != target_angle)
    {
      pickActive = false;
      target_angle = current_angle;
      Serial.println("ERR,STOP");
    }
  }

  if (Serial.available() > 0) //adapted from UR2 CS Lab 04
  {
    char c = Serial.read();
    if (c == '\n')
    {
      if (toolong)
      {
        Serial.println("ERR,TOO_LONG");
      }
      else
      {
        line[len] = '\0';
        handleCommand(buttonPressed);
      }
      len = 0;
      toolong = false;
    }
    else if (c == '\r')
    {}
    else if (len < sizeof(line) - 1)
    {
      line[len++] = c;
    }
    else
    {
      toolong = true;
    }
  }
  now=millis(); //adapted from UR2 CS Lab 04
  if (!stopped && current_angle != target_angle && now-lastChange >= 15)
  {
     if (current_angle < target_angle)
     {
      current_angle ++; 
     }
     else
     {
      current_angle--;
     }
     verticalActuator.write(current_angle);
     lastChange = now;
     if (current_angle == target_angle && !pickActive)
     {
      Serial.println("DONE");
     }
  }
  if (!stopped && pickActive && current_angle == target_angle)
  {
    if (ledChanges == 6)
    {
      pickActive = false;
      Serial.println("DONE");
    }
    else if (now - lastChange >= 500)
    {
      ledOn = !ledOn;
      digitalWrite(led_pin, ledOn ? HIGH : LOW);
      lastChange = now;
      ledChanges++;
      if (ledChanges == 6)
      {
        target_angle = 90;
      }
    }
  }
}

void handleCommand(bool buttonPressed) //adapted from UR2 CS Lab 04
{
  bool release_arm = true;
  unsigned long now = millis();
  char itemType = '\0';
  if (len == 1 && line[0] == '?')
  {
    Serial.println("READY");
  }
  else if (len == 1 && line[0] == 'R') //adapted from UR2 CS Lab 04
  {
    if (buttonPressed)
    {
      Serial.println("ERR,STOP");
    }
    else
    {
      stopped = false;
      digitalWrite(led_pin, LOW);
      Serial.println("OK,R");
    }
  }
  else if (sscanf(line, "S,%d", &desired_angle) ==1)
  {
    if (stopped)
    {
      Serial.println("ERR,STOP");
    }
    else if (current_angle != target_angle)
    {
      Serial.println("ERR,BUSY");
    }
    else
    {
      if (desired_angle < 10)
      {
        desired_angle = 10;
      }
      else if (desired_angle > 170)
      {
        desired_angle = 170;
      }
      target_angle = desired_angle;
      lastChange = millis();
      if (current_angle == desired_angle)
      {
        Serial.println("DONE");
      }
    }
  }
  else if (sscanf(line, "P,%d,%d,%d,%c", &x, &y, &a, &bin) == 4)
  {
    if (bin != 'A' && bin != 'B' && bin != 'C')
    {
      Serial.println("ERR,BIN");
    }
    else if (stopped)
    {
      Serial.println("ERR,STOP");
    }
    else if (pickActive || current_angle != target_angle)
    {
      Serial.println("ERR,BUSY");
    }
    else
    {
      if (bin == 'A')
      {
        target_angle = 45;
      }
      else if (bin == 'B')
      {
        target_angle = 90;
      }
      else
      {
        target_angle = 135;
      }
      lastChange = millis();
      digitalWrite(led_pin, LOW);
      pickActive = true;
      ledChanges = 0;
      ledOn = false;
      lastChange = millis();
    }
  }
  else if (len == 1 && line[0] == 'h')
  {
    if (stopped || buttonPressed)
    {
      Serial.println("ERR,STOP");
      return;
    }
  
    if (pickActive || current_angle != target_angle)
    {
      Serial.println("ERR,BUSY");
      return;
    }
  
    if (goHome())
      Serial.println("DONE,h");
    else
      Serial.println(stopped ? "ERR,STOP" : "ERR,HOME");
  }
  else if (sscanf(line, "M,%d,%d,%c", &xgrip, &ygrip, &itemType) == 3)
  {//adapted from UR2 CS Lab 06
    if (itemType != 's' && itemType != 't')
    {
      Serial.println("ERR,ITEM_TYPE");
    }
    else if (stopped)
    {
      Serial.println("ERR,STOP");
    }
    else if (pickActive)
    {
      Serial.println("ERR,BUSY");
    }
    else
    {
      long linearTarget, rotationTarget;
      if (!xyToTargets(xgrip, ygrip, linearTarget, rotationTarget))
      {
        Serial.println("ERR,REACH");
        return;
      }
      Serial.println("linearTarget: ");
      Serial.println(linearTarget);
      Serial.println("rotationTarget: ");
      Serial.println(rotationTarget);
      //return;
      if (!homed)
      {
        Serial.println("ERR,HOME");
        return;
      }//adapted from UR2 CS Lab 05 State Machine
      if (!moveGripperxy(linearTarget, rotationTarget))
      {
        homed = false;
        Serial.println(stopped ? "ERR,STOP" : "ERR,LIMIT");
        return;
      }

      //Serial.println("DONE");
      //return; 
      
      pickupItem(itemType);
      //Serial.println("DONE");
      //return;
      
      bool atStack = itemType == 's' ? goToSquareStack() : goToTriangleStack();
      if (!atStack)
      {
        homed = false;
        Serial.println(stopped ? "ERR,STOP" : "ERR,LIMIT");
        return;
      }
      
      placeItem(itemType);
      
      if (!goHome())
      {
        Serial.println(stopped ? "ERR,STOP" : "ERR,HOME");
        return;
      }
      
      Serial.println("DONE");
     }
  }
  else 
  {
    Serial.println("ERR,COMMAND");
  }
}
