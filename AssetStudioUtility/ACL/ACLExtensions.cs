using System;
using ACLLibs;

namespace AssetStudio
{
    public static class ACLExtensions
    {
        public static void Process(this ACLClip m_ACLClip, out float[] values, out float[] times)
        {
            switch (m_ACLClip)
            {
                default:
                    values = Array.Empty<float>();
                    times = Array.Empty<float>();
                    break;
            }
        }
    }
}
