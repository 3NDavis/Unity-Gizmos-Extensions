# Gizmos Extensions

A small unity package increasing the number of gizmos avalable for functionality visualization.

![alt text](image.png)

## Instalation
In the package manager go to "install package from git URL..." and paste the following:

`https://github.com/3NDavis/Unity-Gizmos-Extensions.git?path=./Gizmos Extensions`

## Contents
Editor Gizmos:
- Integers (Especially good for numbering arrays of transforms)
- Shapes
    - Rectangle
    - Triangle (Via Rectangle or Circle)
    - Pentagon
    - Hexagon
    - Circle (Allows for any regular polygon)
- Lines
    - Arrow
    - Arc
    - Multisegment Line

![alt text](image-1.png)

Runtime Gizmos:
- Manager
- Default Line Renderer & Material
- Line progression
- Extends all exhisting 2D gizmos and gizmo extension gizmos excep arrows and integers.

![alt text](RuntimeShape.gif)


## Usage
### Editor
Editor functionality is similar to the already exhisting gizmos systems. Just use `Gizmex` instead of `Debug`

``` CSharp
using GizmosExtensions;

public void OnDrawGizmos
{
    //if one side == 0 and opposite is > 0 you draw a triangle
    Gizmex.DrawRectangle(position, rotation, topLength, bottomLength, leftLenght, rightLength, Color.purple);
    
    Gizmex.DrawHexagon(position, rotation, radius, Color.red);
    
    Gizmex.DrawArc(position, rotation, radius, arcLengthDegrees, quality, Color.magenta);
    
    Gizmex.DrawNumber(position, number, Color.green);
}
```

### Runtime
#### How it works
Runtime gizmos requires the `RuntimeGizmosManager` component attatched to a GameObject that is present and configured in the scene. It acts as the manager and object pooler so there is not a ton of line renderers being created/destroyed every frame.

The runtime gizmos themselves are LineRenderers.

The `RuntimeGizmosManager` pools every exhisting runtime gizmo in `Update()`. When you call a function to draw a runtime gizmo the `RuntimeGizmosManager` retrives (or creates) a gizmo and sets the values you passed it. 

> It is reccomended that you use `LateUpdate()` for any RuntimeGizmos since the `RuntimeGizmosManager` will clear the gizmos *every frame* in `Update()`.

![alt text](RuntimeLine.gif)

#### Setup
If you are using assembly definition assets, make sure you have the assembly referenced.

You will need to reference the `GizmosExtensions.RuntimeGizmos` in your script if you wish to use runtime gizmos.

Add `USE_RUNTIME_GIZMOS` to the scripting defines in the player settings. This is in case you want certain builds to not have the runtime gizmos.

#### Scripting
To create a runtime gizmo you will need to generate an array of points that the runtime gizmo manager will populate the linerender(s) with. 
- This can be done with any of the Gizmex shapes or lines.
- More control can be gained by creating a `GizmoLine` Class and passing that to `RuntimeGizmos`

Integers will "work", but will have extra lines in them. The assumption being a sprite or UI component is better to display text elements.

> It is reccomended that you use `LateUpdate()` for any RuntimeGizmos since the `RuntimeGizmosManager` will clear the gizmos *every frame* in `Update()`.

##### GizmoLine
The gizmo line class lets passes in:
- points
- color
- future color (for draw progress)
- draw progress (will draw the line in `color` up to the progress, when it switches to `future color`)

The `points` are the only mandatory value.

##### Example
``` CSharp
using GizmosExtensions;
using GizmosExtensions.RuntimeGizmos;

public void LateUpdate()
{
    RuntimeGizmos.DrawLine(new GizmoLine(line.drawProgress, line.color, line.points));

    RuntimeGizmos.DrawLine(Gizmex.GetArcPoints(position, rotation, radius, quality, arclength));
}
```
