using System;

namespace Reflectify.Specs;

[Flags]
public enum AccessorFlags
{
    None = 0,
    Virtual = 1,
    Static = 2,
    Override = 4
}
