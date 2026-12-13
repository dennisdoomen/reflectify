using System;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using FluentAssertions;
using Xunit;

namespace Reflectify.Specs;

public class PositionalRecordSpecs
{
    [Theory]
    [InlineData(typeof(Person), typeof(string), typeof(int))]
    [InlineData(typeof(Point), typeof(int), typeof(int))]
    [InlineData(typeof(AbstractRecord), typeof(string))]
    [InlineData(typeof(RecordWithCustomEqualityContract), typeof(string))]
    public void The_positional_signature_identifies_the_primary_constructor(Type recordType, params Type[] parameterTypes)
    {
        // Arrange
        ConstructorInfo expected = recordType.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            null, parameterTypes, null);

        // Act
        bool isPositional = recordType.IsPositionalRecord();
        ConstructorInfo constructor = recordType.GetPrimaryConstructor();

        // Assert
        isPositional.Should().BeTrue();
        ((object)constructor).Should().Be(expected);
    }

    [Theory]
    [InlineData(typeof(NominalRecord))]
    [InlineData(typeof(ClassWithPrimaryConstructor))]
    [InlineData(typeof(NonPositionalDerivedRecord))]
    [InlineData(typeof(RecordWithCustomDeconstruct))]
    public void A_type_without_a_generated_positional_signature_has_no_detectable_primary_constructor(Type type)
    {
        // Act
        bool isPositional = type.IsPositionalRecord();
        ConstructorInfo constructor = type.GetPrimaryConstructor();

        // Assert
        isPositional.Should().BeFalse();
        constructor.Should().BeNull();
    }

    [Fact]
    public void Positional_constructor_parameters_map_to_their_declared_properties_in_order()
    {
        // Arrange
        Type type = typeof(Person);
        ParameterInfo[] parameters = type.GetConstructor([typeof(string), typeof(int)]).GetParameters();

        // Act
        PropertyInfo[] properties = parameters.Select(parameter => parameter.GetMatchingProperty()).ToArray();

        // Assert
        properties.Should().Equal(type.GetProperty(nameof(Person.Name)), type.GetProperty(nameof(Person.Age)));
    }

    [Fact]
    public void A_secondary_constructor_parameter_does_not_map_to_a_positional_property()
    {
        // Arrange
        ParameterInfo parameter = typeof(Person).GetConstructor([typeof(string)]).GetParameters().Single();

        // Act
        PropertyInfo property = parameter.GetMatchingProperty();

        // Assert
        property.Should().BeNull();
    }

    [Fact]
    public void A_positional_field_is_not_reported_as_a_property()
    {
        // Arrange
        ParameterInfo parameter = typeof(RecordWithField).GetConstructor([typeof(string)]).GetParameters().Single();

        // Act
        PropertyInfo property = parameter.GetMatchingProperty();

        // Assert
        property.Should().BeNull();
    }

    [Fact]
    public void Only_the_synthesized_equality_contract_is_record_infrastructure()
    {
        // Arrange
        PropertyInfo[] properties = typeof(Person).GetProperties(BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Instance | BindingFlags.DeclaredOnly);
        PropertyInfo expected = typeof(Person).GetProperty("EqualityContract", BindingFlags.NonPublic | BindingFlags.Instance);

        // Act
        PropertyInfo[] infrastructure = properties.Where(property => property.IsRecordInfrastructure()).ToArray();

        // Assert
        infrastructure.Should().Equal(expected);
    }

    [Fact]
    public void A_user_defined_equality_contract_is_not_record_infrastructure()
    {
        // Arrange
        PropertyInfo property = typeof(RecordWithCustomEqualityContract).GetProperty("EqualityContract",
            BindingFlags.NonPublic | BindingFlags.Instance);

        // Act
        bool isInfrastructure = property.IsRecordInfrastructure();

        // Assert
        isInfrastructure.Should().BeFalse();
    }

    private record Person(string Name, int Age)
    {
#pragma warning disable SA1313 // Match the positional property's casing in the overload.
        public Person(string Name)
            : this(Name, 0)
        {
        }
#pragma warning restore SA1313

        public Person(int age, string name)
            : this(name, age)
        {
        }

        public void Deconstruct(out string name) => name = Name;
    }

    [StructLayout(LayoutKind.Auto)]
    private record struct Point(int X, int Y);

    private abstract record AbstractRecord(string Name);

    private record NominalRecord
    {
        public NominalRecord(string name) => Name = name;

        public string Name { get; init; }

        public void Deconstruct(out string name) => name = Name;
    }

    private record NonPositionalDerivedRecord : AbstractRecord
    {
        public NonPositionalDerivedRecord(string name)
            : base(name)
        {
        }
    }

    private sealed class ClassWithPrimaryConstructor(string name)
    {
        public string Name { get; } = name;
    }

    private record RecordWithCustomDeconstruct(string Name)
    {
        public void Deconstruct(out string name) => name = Name;
    }

    private record RecordWithField(string Name)
    {
        public readonly string Name = Name;
    }

    private record RecordWithCustomEqualityContract(string Name)
    {
        protected virtual Type EqualityContract => typeof(RecordWithCustomEqualityContract);
    }
}
