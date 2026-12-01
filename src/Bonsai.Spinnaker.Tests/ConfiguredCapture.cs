namespace Bonsai.Spinnaker.Tests
{
    public class ConfiguredCapture : SpinnakerCapture
    {
        public double Gain { get; set; }

        protected override void Configure(SpinnakerCameraHandle handle)
        {
            base.Configure(handle);
            var camera = handle.GetManagedCamera();
            camera.Gain.Value = Gain;
        }
    }
}
