#nullable enable

using System;
using System.Collections.Generic;
using System.Reflection;
using FluentAssertions;
using JetBrains.Annotations;
using Xunit;

namespace Reflectify.Specs;

public class NullabilityDetailsSpecs
{
    [Fact]
    public void Nullable_value_types_do_not_hide_the_annotations_of_nested_arguments()
    {
        // Arrange
        PropertyInfo property = typeof(AnnotatedMembers).GetProperty(nameof(AnnotatedMembers.Entries))!;

        // Act
        NullabilityDetails details = property.GetNullabilityDetails();

        // Assert
        details.Nullability.Should().Be(Nullability.NotNull);
        details.ElementType.Should().BeNull();
        details.GenericTypeArguments.Should().HaveCount(2);
        details.GenericTypeArguments[0].Nullability.Should().Be(Nullability.NotNull);
        NullabilityDetails value = details.GenericTypeArguments[1];
        value.Type.Should().Be(typeof((int, string[])?));
        value.Nullability.Should().Be(Nullability.Nullable);
        value.GenericTypeArguments.Should().HaveCount(2);
        value.GenericTypeArguments[0].Nullability.Should().Be(Nullability.NotNull);
        NullabilityDetails names = value.GenericTypeArguments[1];
        names.Nullability.Should().Be(Nullability.NotNull);
        (names.ElementType?.Nullability).Should().Be(Nullability.Nullable);
#if NET6_0_OR_GREATER
        AssertMatchesRuntime(details, new NullabilityInfoContext().Create(property));
#endif
    }

    [Theory]
    [InlineData(typeof(AnnotatedMembers), nameof(AnnotatedMembers.Names), Nullability.Nullable)]
    [InlineData(typeof(ObliviousMembers), nameof(ObliviousMembers.Names), Nullability.Unknown)]
    public void Jagged_arrays_report_each_level_of_element_nullability(Type declaringType, string fieldName, Nullability expected)
    {
        // Arrange
        FieldInfo field = declaringType.GetField(fieldName)!;

        // Act
        NullabilityDetails details = field.GetNullabilityDetails();

        // Assert
        details.Nullability.Should().Be(expected);
        details.ElementType.Should().NotBeNull();
        details.ElementType!.Nullability.Should().Be(expected);
        NullabilityDetails? element = details.ElementType.ElementType;
        element.Should().NotBeNull();
        element!.Type.Should().Be(typeof(string));
        element.Nullability.Should().Be(expected);
        element.ElementType.Should().BeNull();
        details.GenericTypeArguments.Should().BeEmpty();
#if NET6_0_OR_GREATER
        AssertMatchesRuntime(details, new NullabilityInfoContext().Create(field));
#endif
    }

    [Fact]
    public void A_by_ref_parameter_uses_the_methods_nullable_context()
    {
        // Arrange
        ParameterInfo parameter = typeof(ObliviousMembers).GetMethod(nameof(ObliviousMembers.Accept))!.GetParameters()[0];

        // Act
        NullabilityDetails details = parameter.GetNullabilityDetails();

        // Assert
        details.Type.Should().Be(typeof(List<string>).MakeByRefType());
        details.Nullability.Should().Be(Nullability.Nullable);
        details.GenericTypeArguments.Should().ContainSingle().Which.Nullability.Should().Be(Nullability.Nullable);
#if NET6_0_OR_GREATER
        AssertMatchesRuntime(details, new NullabilityInfoContext().Create(parameter));
#endif
    }

    [Fact]
    public void Setter_only_properties_report_the_nullability_of_the_value_they_accept()
    {
        // Arrange
        PropertyInfo property = typeof(AnnotatedMembers).GetProperty(nameof(AnnotatedMembers.SetterOnly))!;

        // Act
        NullabilityDetails details = property.GetNullabilityDetails();

        // Assert
        details.Nullability.Should().Be(Nullability.NotNull);
        details.GenericTypeArguments.Should().ContainSingle().Which.Nullability.Should().Be(Nullability.Nullable);
    }

#if NET6_0_OR_GREATER
    private static void AssertMatchesRuntime(NullabilityDetails actual, NullabilityInfo expected)
    {
        actual.Type.Should().Be(expected.Type);
        actual.Nullability.ToString().Should().Be(expected.ReadState.ToString());
        actual.GenericTypeArguments.Should().HaveSameCount(expected.GenericTypeArguments);
        for (int index = 0; index < expected.GenericTypeArguments.Length; index++)
        {
            AssertMatchesRuntime(actual.GenericTypeArguments[index], expected.GenericTypeArguments[index]);
        }

        if (expected.ElementType is { } element)
        {
            actual.ElementType.Should().NotBeNull();
            AssertMatchesRuntime(actual.ElementType!, element);
        }
        else
        {
            actual.ElementType.Should().BeNull();
        }
    }
#endif

    [UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
    private sealed class AnnotatedMembers
    {
        public string?[]?[]? Names = [];

        public Dictionary<string, (int Number, string?[] Names)?> Entries { get; } = new();

        public List<string?> SetterOnly
        {
            set
            {
            }
        }
    }

#nullable disable
    [UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
    private sealed class ObliviousMembers
    {
        public string[][] Names = [];

#nullable enable
        public static void Accept(in List<string?>? names)
        {
        }
    }
}
