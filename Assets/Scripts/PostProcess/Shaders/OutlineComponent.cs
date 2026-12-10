using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Shaders {
    [Serializable]
    [DisplayInfo(name = "Outline")]
    [VolumeComponentMenu("Krampus/Outline")]
    public class OutlineComponent : VolumeComponent, IPostProcessComponent {
        public ClampedFloatParameter intensity = new ClampedFloatParameter(1.0f, 0.0f, 5.0f);
        public ClampedFloatParameter noiseIntensity = new ClampedFloatParameter(0.005f, 0.0f, 0.1f);
        public ClampedFloatParameter secondary = new ClampedFloatParameter(0.7f, 0.0f, 1.0f);
        public ClampedFloatParameter noiseScale = new ClampedFloatParameter(0.001f, 0.0f, 0.1f);
        public ColorParameter color = new ColorParameter(Color.black);
        public ClampedFloatParameter thickness = new ClampedFloatParameter(1.0f, 0.0f, 5.0f);
        public ClampedFloatParameter depthSensitivity = new ClampedFloatParameter(10.0f, 0.0f, 100.0f);

        public bool IsActive() => intensity.value > 0.0f;
    }
}