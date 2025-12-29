#pragma warning disable SA1600
#pragma warning disable SA1402

namespace System.Runtime.CompilerServices
{
    [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.Property | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.GenericParameter)]
    internal sealed class NullableAttribute : Attribute
    {
        public readonly byte[] NullableFlags;

        public NullableAttribute(byte nullableFlag)
        {
            NullableFlags = new byte[] { nullableFlag };
        }

        public NullableAttribute(byte[] nullableFlags)
        {
            NullableFlags = nullableFlags;
        }
    }

    [AttributeUsage(AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface | AttributeTargets.Delegate | AttributeTargets.Enum)]
    internal sealed class NullableContextAttribute : Attribute
    {
        public readonly byte Flag;

        public NullableContextAttribute(byte flag)
        {
            Flag = flag;
        }
    }

    [AttributeUsage(AttributeTargets.Assembly)]
    internal sealed class NullablePublicOnlyAttribute : Attribute
    {
    }
}
