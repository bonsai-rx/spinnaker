using SpinnakerNET;

namespace Bonsai.Spinnaker
{
    /// <summary>
    /// Represents a handle to the Spinnaker camera being configured before acquisition starts.
    /// </summary>
    /// <remarks>
    /// The camera is owned by the capture operator, and is valid only for the duration of the
    /// configuration call that receives this handle.
    /// </remarks>
    public readonly ref struct SpinnakerCameraHandle
    {
        readonly IManagedCamera camera;

        internal SpinnakerCameraHandle(IManagedCamera camera)
        {
            this.camera = camera;
        }

        /// <summary>
        /// Gets the managed camera object referenced by this handle.
        /// </summary>
        /// <returns>The managed camera object for the camera being configured.</returns>
        public IManagedCamera GetManagedCamera()
        {
            return camera;
        }
    }
}
