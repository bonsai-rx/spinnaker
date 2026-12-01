---
title: Getting started
---

# Getting started

`Bonsai.Spinnaker` acquires images from FLIR cameras through the Spinnaker SDK installed on the machine. Spinnaker SDK 4.x is supported.

## Installing the Spinnaker SDK

Download and install the [Spinnaker SDK] from Teledyne Vision Solutions. The package locates the SDK through the installation folder recorded by its installer.

If the Spinnaker SDK is missing, starting a workflow that acquires images fails with an error stating that the `SpinnakerNET_v140` assembly could not be loaded.

## Installing the package

Install `Bonsai.Spinnaker` using the [Bonsai package manager](https://bonsai-rx.org/docs/articles/packages.html). The package does not include the Spinnaker SDK, and uses the SDK installed on the machine when the workflow runs.

## Acquiring images

The [`SpinnakerCapture`] operator acquires images from a single camera and emits each image together with its chunk data. Its properties select the camera and the color conversion:

- `SerialNumber` selects the camera. The property lists the serial numbers of the cameras connected to the machine.
- `Index` selects the camera by its position among the connected cameras when no serial number is set. If neither is set, the first camera is used.
- `ColorProcessing` specifies the algorithm that converts Bayer pattern images to color. `Default` uses nearest neighbor interpolation, and `NoColorProcessing` emits the raw sensor values as a single-channel image.

Acquisition starts when the workflow starts. When a sequence is connected to the operator, acquisition waits for the first notification of that sequence.

The operator enables chunk data and continuous acquisition, and leaves every other camera setting unchanged. Settings such as exposure time and gain are those already configured on the camera, for example in SpinView.

Images in monochrome pixel formats are emitted as single-channel images, and packed 10-bit and 12-bit formats are expanded to 16 bits per pixel. Bayer formats are converted to color as specified by `ColorProcessing`, and any other pixel format raises an error when the first image arrives.

## Reading chunk data

Each frame carries chunk data with additional information about the image, such as the frame identifier, the timestamp, the exposure time and the status of the input and output lines. The operator enables every chunk the camera provides, and the [`ChunkData`] property of each frame exposes the chunk fields as properties, which can be selected directly in the workflow.

## Configuring the camera in code

Packages that extend `SpinnakerCapture` can configure the camera before acquisition starts by overriding [`Configure`]. The camera is obtained from the handle with `GetManagedCamera`, and is only valid during the call. The default implementation enables chunk data and continuous acquisition, so an override calls the base method to keep them.

Properties of a derived operator should not use types from the Spinnaker SDK, which prevent the operator from loading before the SDK is located. The overload of `Configure` taking `IManagedCamera` is obsolete for the same reason.

<!-- Reference Style Links -->
[Spinnaker SDK]: https://www.teledynevisionsolutions.com/products/spinnaker-sdk/
[`SpinnakerCapture`]: xref:Bonsai.Spinnaker.SpinnakerCapture
[`ChunkData`]: xref:Bonsai.Spinnaker.SpinnakerDataFrame.ChunkData
[`Configure`]: xref:Bonsai.Spinnaker.SpinnakerCapture.Configure(Bonsai.Spinnaker.SpinnakerCameraHandle)
