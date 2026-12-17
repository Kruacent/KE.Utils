using AdminToys;
using Exiled.API.Features;
using Exiled.API.Features.Toys;
using Exiled.API.Structs;
using KE.Utils.API.Features.Models.Interfaces;
using Mirror;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using Light = Exiled.API.Features.Toys.Light;
using TextToy = LabApi.Features.Wrappers.TextToy;

namespace KE.Utils.API.Features.Models
{
    public abstract class ModelBase : IModel
    {

        protected HashSet<Transform> Transform = new();

        public virtual bool Create(Transform parent)
        {
            try
            {
                CreateModel(parent);
                
                return Transform.Add(parent);
            }
            catch(Exception e)
            {
                Log.Error(e);
                return false;
            }
        }

        public virtual void Destroy(Transform parent)
        {
            NetworkServer.Destroy(parent.gameObject);
        }


        protected abstract void CreateModel(Transform parent);




        public static readonly PrimitiveSettings baseSettings = new(PrimitiveToyType.Cube, AdminToys.PrimitiveFlags.Visible, Color.white, Vector3.zero, Vector3.zero, Vector3.one, false);
        protected virtual PrimitiveObjectToy CreatePrimitive(Transform parent, PrimitiveType type, Vector3 localPosition,Quaternion localRotation,Vector3 localScale,Color32 color,byte movementSmoothing = 0,bool collidable = true)
        {
            Primitive prim = Primitive.Create(baseSettings);
            

            prim.Transform.parent = parent;
            prim.Type = (PrimitiveToyType)type;
            prim.Transform.localPosition = localPosition;
            prim.Transform.localRotation = localRotation;
            prim.Transform.localScale = localScale;
            prim.Color = color;
            prim.MovementSmoothing = movementSmoothing;

            prim.Collidable = collidable;

            prim.Spawn();

            return prim.Base;
        }

        protected PrimitiveObjectToy CreateEmptyPrimitive(Transform parent, Vector3 localPosition, Quaternion localRotation, Vector3 localScale)
        {
            Primitive prim = Primitive.Create(baseSettings);


            prim.Transform.parent = parent;
            prim.Transform.localPosition = localPosition;
            prim.Transform.localRotation = localRotation;
            prim.Transform.localScale = localScale;
            prim.MovementSmoothing = 0;
            prim.Flags = PrimitiveFlags.None;

            prim.Spawn();

            return prim.Base;
        }

        protected Light CreateLight(Transform parent, Vector3 localPosition, Quaternion localRotation, Vector3 localScale, Color32 color,LightType lightType,float intensity,float range)
        {
            Light light = Light.Create(spawn: false);


            light.Transform.parent = parent;
            light.Intensity = intensity;
            light.LightType = lightType;
            light.Range = range;
            light.Transform.localPosition = localPosition;
            light.Transform.localRotation = localRotation;
            light.Transform.localScale = localScale;
            light.Color = color;
            light.MovementSmoothing = 0;

            light.Spawn();

            return light;
        }

        protected InteractableToy CreateInteractable(Transform parent, Vector3 localPosition, Quaternion localRotation, Vector3 localScale, InvisibleInteractableToy.ColliderShape shape)
        {
            InteractableToy interactable = InteractableToy.Create(parent: parent, shape: shape, interactionDuration: 0, isLocked: false, spawn: false);

            interactable.Transform.localPosition = localPosition;
            interactable.Transform.localRotation = localRotation;
            interactable.Transform.localScale = localScale;
            interactable.MovementSmoothing = 0;

            interactable.Spawn();

            return interactable;
        }

        protected Waypoint CreateWaypoint(Transform parent, Vector3 localPosition, Quaternion localRotation, Vector3 localScale)
        {
            Waypoint waypoint = Waypoint.Create(parent, localPosition, localRotation, localScale, 0, true, false);
            waypoint.MovementSmoothing = 0;

            waypoint.Spawn();

            return waypoint;
        }



        protected TextToy CreateText(Transform parent, Vector3 localPosition, Quaternion localRotation, Vector3 localScale)
        {
            TextToy text = TextToy.Create(localPosition, localRotation, localScale, parent, false);
            text.MovementSmoothing = 0;

            text.Spawn();

            return text;

        }

    }
}
