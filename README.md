# UR2-Pick-and-Place
Source code for pick-and-place robotic arm project. Utilizes Windows Forms application to process webcam input, compute transformation, and operate robotic system over serial communication<br>

Team member: Emma Harrison<br>
Role: Developer, Mechanical Design, Construction, Testing, Debugging, Demonstration<br>

# Setup:<br>
Required Components:<br>
  Actuators:<br>
    Nema 17 Stepper Motor w/ 27:1 Planetary Gearbox<br>
    Nema 17 Stepper Motor w/ 400mm T8 Lead Screw<br>
    45KG Servo Motor<br>
    Adafruit 5V Electromagnet w/ 10Kg Holding Force<br>
    Custom-designed actuator mounts<br>
  <br>
  Controllers:<br>
    TMC2208 SilentStepStick Stepper Motor Driver (x2)<br>
    Adafruit MOSFET Driver 5648<br>
    Arduino MEGA 2560<br>
  <br>
  Camera System:<br>
    Logitech C270 Webcam<br>
    Custom-designed camera tripod mount<br>
<br>
  Misc:<br>
    Benchtop power supply capable of providing +12V and +5V<br>
    LED, 330 ohm resistor, push button<br>
    Laptop capable of running the code provided in this repository<br>
<br>
Workspace:<br>
    Once assembled, securely mount robot to a tabletop or large, open surface. Draw a line extending from the robotic system mount approximately 9 inches forward, perpendicular to the edge of the mounting surface. Center a piece of 8.5" x 11" printer paper along this line, with the absolute center of the paper lying exactly 9" from the base of the robot. Setup the camera such that it is capable of viewing the entire sheet of paper from overhead, as close to an overhead (90 deg) angle as possible using the developed mount. <br>
<br>
Wiring:<br>
  Wire the actuators, controllers, Arduino, and other components as depicted in the following wiring setup diagram:<br>
  <img width="3194" height="2446" alt="Wiring-Setup-Pick_and_place" src="https://github.com/user-attachments/assets/0692d614-b3d7-482f-9b4b-a75d59e6c745" />
<br>
To START the robot:<br>
Apply 12V DC to both motor controllers, 5V DC to the electromagnet and servomotor<br>
Connect the Arduino MEGA and Logitech webcam to the computer over USB<br>
Upload latest Arduino code to MEGA<br>
Initiate Windows Forms App Code<br>
Once the form loads, choose the COM port corresponding to the Arduino MEGA and tune the saturation slider to isolate the shapes in the output image<br>
Once the MEGA sends the first "READY" message, click "START"<br>
<br>
To STOP the robot:<br>
Press the KILL Switch <br>
OR <br>
click "STOP" on the Windows from to stop sending new motion targets<br>
OR <br>
Disconnect Input Power<br>

<br>
Serial Command Protocol:<br>
  PC -> Robot<br>
    M,<x>,<y>,<type><br> 
      where M indicates a motion command,<br>
      <x> indicates the gripper x position in mm,<br> 
      <y> indicates the gripper y position in mm,<br>
      <type> indicates the detected shape of the current target<br><br>
    P,<x>,<y>,<a>,<bin><br>
      where P indicates a practice motion command,<br>
      <x> indicates the gripper x position in mm,<br>
      <y> indicates the gripper y position in mm,<br>
      <a> indicates the angle theta in degrees,<br><br>
      <bin> indicates the sorting bin determined by the shape and color within the simulator<br><br>
    S,<a><br>
      where S indicates a practice servo motion command,<br>
      <a> indicates the desired servo angle<br><br>
    R<br>
      where R resets a kill-switch latch<br><br>
    ?<br>
      where ? indicates a request for the current system status<br><br>
  Robot -> PC<br>
    READY<br>
      indicates system is ready at startup to begin receiving motion commands<br><br>
    DONE<br>
      indicates the completion of a motion command<br><br>
    OK,R<br>
      indicates system has been reset from kill-switch trigger<br><br>
    ERR,<reason><br>
      indicates robotic system has entered an error state due to <reason><br>
      <reason> may include any of the following:<br>
        STOP<br>
          Kill-switch triggered<br>
        TOO_LONG<br>
          provided command has too many characters for command parser<br>
        BUSY<br>
          robot is busy, command cannot be processed yet<br>
        BIN<br>
          provided sorting bin is not valid<br>
        HOME<br>
          robot was not returned to home position as expected after previous motion command<br>
        COMMAND<br>
          provided command cannot be interpreted <br><br>

Known Issues<br>
-Rotational actuator suffers from slipping within the coupling<br>
  Solution: Redesign coupling, use adhesive and shims in meantime<br>
-Camera h-transform can change with positional change of camera<br>
  Solution: Perform recalibration with calculated positions<br>
-Wiring can be messy and disorganized<br>
  Solution: add headers, designated pin wiring to improve debugging process<br>
    
