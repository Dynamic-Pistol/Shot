namespace Shot.GUI;

//Temp file to hold functions incase ever needed again!
public class Raycaster
{
    /*

       private void ScreenPosToWorldRay(out Vector3 rayOrigin, out Vector3 rayDirection)
       {
           // Vector3 pixelVec = new Vector3(MouseState.X, ClientSize.Y - MouseState.Y, -1);
           //
           // var viewInv = _camera.view.Inverted();
           // var proj = _camera.projection;
           //
           // Matrix4.Mult(in viewInv,in  proj, out var vp);
           //
           // var res = Vector3.Unproject(pixelVec, 0, 0, ClientSize.X, ClientSize.Y, 0.1f, 100f, vp);
           // var pos = _camera.Position;
           // var direction = Vector3.Normalize(res - pos);
           // return direction;
           
           // float x = 2.0f * (MouseState.X / (float)ClientSize.X) - 1;
           // float y = 1 - 2.0f * (MouseState.Y / (float)ClientSize.Y);
           //
           // var screenPos = new Vector4(x, -y, -1, 1);
           //
           // var projView = _camera.projection * _camera.view;
           // var invertedProjView =  Matrix4.Invert(projView);
           //
           // var worldSpace = screenPos * invertedProjView;
           //
           // return _camera.Position - worldSpace.Xyz.Normalized();

           Vector4 rayStart = new Vector4(
               (MouseState.X / ClientSize.X - 0.5f) * 2f,
               (MouseState.Y / ClientSize.Y - 0.5f) * 2f,
               -1f,
               +1f
           );
           Vector4 rayEnd = new Vector4(
               (MouseState.X / ClientSize.X - 0.5f) * 2f,
               (MouseState.Y / ClientSize.Y - 0.5f) * 2f,
               0f,
               1f
           );
           
           
           var invertedMatrix = Matrix4.Invert(_camera.view * _camera.projection);
           
           var rayStartWorld = invertedMatrix * rayStart;
           rayStartWorld /= rayStartWorld.W;
           var rayEndWorld = invertedMatrix * rayEnd;
           rayEndWorld /= rayEndWorld.W;
           
           var rayDirWorld = Vector3.Normalize(rayEndWorld.Xyz - rayStartWorld.Xyz);

           rayOrigin = rayStartWorld.Xyz;
           rayDirection = rayDirWorld;

           // Vector4 rayClip = new Vector4(
           //     2.0f * MouseState.X / ClientSize.X - 1.0f,
           //     1.0f - 2.0f * MouseState.Y / ClientSize.Y,
           //     -1.0f,
           //     1.0f
           // );
           //
           // var rayEye = _camera.Projection.Inverted() * rayClip;
           // rayEye /= rayEye.W;
           //
           //
           // var rayDirWorld = (_camera.View.Inverted() * rayEye).Xyz;// / rayEye.W;
           // rayDirWorld = (Matrix4.Identity.Inverted() * rayDirWorld);
           // rayDirWorld = rayDirWorld.Normalized();
           //
           // return rayDirWorld;

           //     var invView = _camera.View.Inverted();
           //     var invProj = _camera.Projection.Inverted();
           //     
           //     Vector4.TransformRow(in rayClip, in invProj, out rayClip);
           //     Vector4.TransformRow(in rayClip, in invView, out rayClip);
           //     
           //     rayClip.Xyz /= rayClip.W;
           //     rayClip.Normalize();
           //
           //     return rayClip.Xyz;
       }

       private bool RayCastObject(Vector3 rayOrigin,
           Vector3 rayDirection,
           Vector3 aabbMin,
           Vector3 aabbMax,
           Matrix4 modelMatrix)
       {
           var tMin = 0.0f;
           var tMax = 100000.0f;

           var oobPositionWorldSpace = new Vector3(modelMatrix.Row3.X, modelMatrix.Row3.Y, modelMatrix.Row3.Z);

           var delta = oobPositionWorldSpace - rayOrigin;
           {
               var xAxis = new Vector3(modelMatrix.Row0.X, modelMatrix.Row0.Y, modelMatrix.Row0.Z);
               var e = Vector3.Dot(xAxis, delta);
               var f = Vector3.Dot(rayDirection, xAxis);
               if (MathF.Abs(f) > 0.001f)
               {
                   var t1 = (e + aabbMin.X) / f;
                   var t2 = (e + aabbMax.X) / f;

                   if (t1 > t2)
                   {
                       (t1, t2) = (t2, t1);
                   }

                   if (t2 < tMax)
                   {
                       tMax = t2;
                   }

                   if (t1 > tMin)
                   {
                       tMin = t1;
                   }

                   if (tMax < tMin)
                   {
                       return false;
                   }
               }
               else if (-e + aabbMin.Z > 0.0f || -e + aabbMax.Z < 0.0f)
               {
                   return false;
               }
           }

           {
               var yAxis = new Vector3(modelMatrix.Row1.X, modelMatrix.Row1.Y, modelMatrix.Row1.Z);
               var e = Vector3.Dot(yAxis, delta);
               var f = Vector3.Dot(rayDirection, yAxis);

               if (MathF.Abs(f) > 0.001f)
               {
                   var t1 = (e + aabbMin.Y) / f;
                   var t2 = (e + aabbMax.Y) / f;

                   if (t1 > t2)
                   {
                       (t1, t2) = (t2, t1);
                   }

                   if (t2 < tMax)
                   {
                       tMax = t2;
                   }

                   if (t1 > tMin)
                   {
                       tMin = t1;
                   }

                   if (tMax < tMin)
                   {
                       return false;
                   }
               }

               else if (-e + aabbMin.Z > 0.0f || -e + aabbMax.Z < 0.0f)
               {
                   return false;
               }
           }

           {
               var zAxis = new Vector3(modelMatrix.Row2.X, modelMatrix.Row2.Y, modelMatrix.Row2.Z);
               var e = Vector3.Dot(zAxis, delta);
               var f = Vector3.Dot(rayDirection, zAxis);

               var t1 = (e + aabbMin.Z) / f;
               var t2 = (e + aabbMax.Z) / f;
               if (MathF.Abs(f) > 0.001f)
               {
                   if (t1 > t2)
                   {
                       (t1, t2) = (t2, t1);
                   }

                   if (t2 < tMax)
                   {
                       tMax = t2;
                   }

                   if (t1 > tMin)
                   {
                       tMin = t1;
                   }

                   if (tMax < tMin)
                   {
                       return false;
                   }
               }
               else if (-e + aabbMin.Z > 0.0f || -e + aabbMax.Z < 0.0f)
               {
                   return false;
               }
           }

           return true;
       }
       */
}