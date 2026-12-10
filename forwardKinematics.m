clear
clc
syms g1 l1 l2 nx ox ax px ny oy ay py nz oz az pz
RHS = [nx ox ax px; ny oy ay py; nz oz az pz; 0 0 0 1];
A1 = [cosd(90-g1) 0 -sind(90-g1) 0; sind(90-g1) 0 cosd(90-g1) 0; 0 -1 0 105.5; 0 0 0 1];
A2 = [1 0 0 56; 0 0 1 0; 0 -1 0 (l1+80); 0 0 0 1];
A3 = [1 0 0 0; 0 1 0 0; 0 0 1 (l2+72); 0 0 0 1];

Th0 = simplify(A1*A2*A3)
%uT0 = [1 0 0 l1; 0 1 0 l2; 0 0 1 0; 0 0 0 1];
%uTH = simplify(uT0*Th0)
res1 = simplify(inv(A1)*RHS)
res2 = simplify(A2*A3)

positionEqns = simplify(res1(1:3, 4) == res2(1:3, 4))