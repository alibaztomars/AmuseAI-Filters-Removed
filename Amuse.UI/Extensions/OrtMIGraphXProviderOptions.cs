// Custom MIGraphX Provider Options for ONNX Runtime
// This provides compatibility with the custom ONNX Runtime MIGraphX build used by Amuse

using System;
using System.Runtime.InteropServices;
using Microsoft.ML.OnnxRuntime;

namespace Microsoft.ML.OnnxRuntime
{
    /// <summary>
    /// MIGraphX execution provider options for AMD GPUs.
    /// </summary>
    public class OrtMIGraphXProviderOptions
    {
        /// <summary>
        /// Gets or sets the device identifier.
        /// </summary>
        public int DeviceId { get; set; } = 0;

        /// <summary>
        /// Gets or sets the model cache directory for compiled MIGraphX models.
        /// </summary>
        public string ModelCacheDir { get; set; }

        /// <summary>
        /// Gets or sets whether to enable FP16 mode.
        /// </summary>
        public bool Fp16Enable { get; set; } = false;

        /// <summary>
        /// Gets or sets whether to enable INT8 mode.
        /// </summary>
        public bool Int8Enable { get; set; } = false;

        /// <summary>
        /// Gets or sets whether to enable exhaustive tuning.
        /// </summary>
        public bool ExhaustiveTune { get; set; } = false;

        /// <summary>
        /// Gets or sets the memory limit for MIGraphX arena.
        /// </summary>
        public ulong MemLimit { get; set; } = 0;
    }

    /// <summary>
    /// Extension methods for SessionOptions to support MIGraphX execution provider.
    /// </summary>
    public static class SessionOptionsMIGraphXExtensions
    {
        /// <summary>
        /// Appends MIGraphX execution provider to session options with specified options.
        /// </summary>
        /// <param name="sessionOptions">The session options.</param>
        /// <param name="options">MIGraphX provider options.</param>
        public static void AppendExecutionProvider_MIGraphX(this SessionOptions sessionOptions, OrtMIGraphXProviderOptions options)
        {
            if (options == null)
                throw new ArgumentNullException(nameof(options));

            // Use the built-in MIGraphX append with device ID
            // The native MIGraphX provider will handle the rest
            var providerOptions = new System.Collections.Generic.Dictionary<string, string>
            {
                { "device_id", options.DeviceId.ToString() }
            };

            if (!string.IsNullOrEmpty(options.ModelCacheDir))
            {
                providerOptions["migraphx_save_compiled_model"] = "1";
                providerOptions["migraphx_load_compiled_model"] = "1";
                providerOptions["migraphx_save_model_path"] = options.ModelCacheDir;
                providerOptions["migraphx_load_model_path"] = options.ModelCacheDir;
            }

            if (options.Fp16Enable)
                providerOptions["migraphx_fp16_enable"] = "1";

            if (options.Int8Enable)
                providerOptions["migraphx_int8_enable"] = "1";

            if (options.ExhaustiveTune)
                providerOptions["migraphx_exhaustive_tune"] = "1";

            if (options.MemLimit > 0)
                providerOptions["migraphx_mem_limit"] = options.MemLimit.ToString();

            // Use the generic AppendExecutionProvider method with provider name and options
            sessionOptions.AppendExecutionProvider("MIGraphX", providerOptions);
        }
    }
}
