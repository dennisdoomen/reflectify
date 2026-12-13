using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using FluentAssertions;
using JetBrains.Annotations;
using Xunit;

namespace Reflectify.Specs;

public class ParameterInfoExtensionsSpecs
{
    public class GetFriendlyName
    {
        [Fact]
        public void Parameters_display_their_passing_modifiers_and_top_level_nullability()
        {
            // Arrange
            MethodInfo method = typeof(Example).GetMethod(nameof(Example.Update));

            // Act
            string name = method.GetFriendlyName();

            // Assert
            name.Should().Be("Update(ref string? name, in int id, out int? number, ref readonly DateTime date, params int[] values)");
        }

        [Theory]
        [InlineData(0, "string? name = null")]
        [InlineData(1, "string label = \"a\\\"b\\n\"")]
        [InlineData(2, "bool enabled = true")]
        [InlineData(3, "DayOfWeek day = DayOfWeek.Monday")]
        [InlineData(4, "float fraction = 1.5F")]
        [InlineData(5, "char separator = '\\t'")]
        public void An_optional_parameter_displays_its_default_as_a_csharp_literal(int position, string expected)
        {
            // Arrange
            ParameterInfo parameter = typeof(Example).GetMethod(nameof(Example.Optional))!.GetParameters()[position];

            // Act
            string declaration = parameter.GetFriendlyName();

            // Assert
            declaration.Should().Be(expected);
        }

        [Fact]
        public void A_parameter_can_inherit_nullable_context_from_its_method()
        {
            // Arrange
            ParameterInfo parameter = typeof(Example).GetMethod(nameof(Example.AcceptNullable))!.GetParameters()[0];

            // Act
            string declaration = parameter.GetFriendlyName();

            // Assert
            declaration.Should().Be("string? name");
        }

        [Fact]
        public void A_date_default_is_represented_without_locale_specific_text()
        {
            // Arrange
            ParameterInfo parameter = typeof(Example).GetMethod(nameof(Example.Date))!.GetParameters()[0];

            // Act
            string declaration = parameter.GetFriendlyName();

            // Assert
            declaration.Should().Be("DateTime date = default");
        }

        [Theory]
        [InlineData(0, "long signed = 1L")]
        [InlineData(1, "ulong unsigned = 1UL")]
        [InlineData(2, "uint count = 1U")]
        [InlineData(3, "double fraction = 1D")]
        public void Numeric_defaults_include_their_type_suffix(int position, string expected)
        {
            // Arrange
            ParameterInfo parameter = typeof(Example).GetMethod(nameof(Example.Numbers))!.GetParameters()[position];

            // Act
            string declaration = parameter.GetFriendlyName();

            // Assert
            declaration.Should().Be(expected);
        }

#nullable enable annotations
        private sealed class Example
        {
#pragma warning disable AV1553, AV1561, AV1562 // The signatures exercise C# optional defaults and passing modifiers.
            [UsedImplicitly]
            public static void Update(ref string? name, in int id, out int? number, ref readonly DateTime date, params int[] values)
            {
                number = null;
            }

            [UsedImplicitly]
            public static void Optional(string? name = null, string label = "a\"b\n", bool enabled = true,
                DayOfWeek day = DayOfWeek.Monday, float fraction = 1.5F, char separator = '\t')
            {
            }

            [UsedImplicitly]
            public static void Numbers(long signed = 1L, ulong unsigned = 1UL, uint count = 1U, double fraction = 1D)
            {
            }
#pragma warning restore AV1553, AV1561, AV1562

            [UsedImplicitly]
            public static void Date([Optional, DateTimeConstant(0)] DateTime date)
            {
            }

            [UsedImplicitly]
            public static void AcceptNullable(string? name)
            {
            }
        }
#nullable restore annotations
    }

    [Fact]
    public void Can_determine_a_parameter_has_an_attribute()
    {
        // Arrange
        ParameterInfo parameter = typeof(ClassWithAttributedParameter).GetMethod("Method")!.GetParameters()[0];

        // Act / Assert
        parameter.HasAttribute<CustomParameterAttribute>().Should().BeTrue();
    }

    [Fact]
    public void Can_determine_a_parameter_does_not_have_an_attribute()
    {
        // Arrange
        ParameterInfo parameter = typeof(ClassWithAttributedParameter).GetMethod("Method")!.GetParameters()[0];

        // Act / Assert
        parameter.HasAttribute<CLSCompliantAttribute>().Should().BeFalse();
    }

    [Fact]
    public void Can_determine_a_parameter_has_an_attribute_using_a_specific_predicate()
    {
        // Arrange
        ParameterInfo parameter = typeof(ClassWithAttributedParameter).GetMethod("Method")!.GetParameters()[0];

        // Act / Assert
        parameter.HasAttribute<CustomParameterAttribute>(attribute =>
            attribute.Reason.StartsWith("Specific")).Should().BeTrue();
    }

    [Fact]
    public void Can_determine_a_parameter_has_an_attribute_that_does_not_meet_a_predicate()
    {
        // Arrange
        ParameterInfo parameter = typeof(ClassWithAttributedParameter).GetMethod("Method")!.GetParameters()[0];

        // Act / Assert
        parameter.HasAttribute<CustomParameterAttribute>(predicate =>
            predicate.Reason.Contains("Other")).Should().BeFalse();
    }

    [Fact]
    public void The_predicate_must_not_be_null()
    {
        // Arrange
        ParameterInfo parameter = typeof(ClassWithAttributedParameter).GetMethod("Method")!.GetParameters()[0];

        // Act
        var act = () => parameter.HasAttribute<CustomParameterAttribute>(null);

        // Assert
        act.Should().Throw<ArgumentNullException>().WithMessage("*predicate*");
    }

    [Fact]
    public void Can_determine_a_parameter_has_an_attribute_in_hierarchy()
    {
        // Arrange
        ParameterInfo parameter = typeof(ClassWithAttributedParameter).GetMethod("Method")!.GetParameters()[0];

        // Act / Assert
        parameter.HasAttributeInHierarchy<CustomParameterAttribute>().Should().BeTrue();
    }

    [Fact]
    public void Can_determine_a_parameter_does_not_have_an_attribute_in_hierarchy()
    {
        // Arrange
        ParameterInfo parameter = typeof(ClassWithAttributedParameter).GetMethod("Method")!.GetParameters()[0];

        // Act / Assert
        parameter.HasAttributeInHierarchy<CLSCompliantAttribute>().Should().BeFalse();
    }

    [Fact]
    public void Can_determine_a_parameter_has_an_attribute_in_hierarchy_using_a_specific_predicate()
    {
        // Arrange
        ParameterInfo parameter = typeof(ClassWithAttributedParameter).GetMethod("Method")!.GetParameters()[0];

        // Act / Assert
        parameter.HasAttributeInHierarchy<CustomParameterAttribute>(attribute =>
            attribute.Reason.StartsWith("Specific")).Should().BeTrue();
    }

    [Fact]
    public void Finds_an_overridden_parameter_attribute_in_hierarchy_using_a_specific_predicate()
    {
        // Arrange
        ParameterInfo parameter = typeof(DerivedClass).GetMethod("Method")!.GetParameters()[0];

        // Act / Assert
        parameter.HasAttributeInHierarchy<CustomParameterAttribute>(attribute =>
            attribute.Reason.StartsWith("Inherited")).Should().BeTrue();
    }

    [Fact]
    public void Ignores_the_attribute_in_hierarchy_if_the_predicate_for_a_parameter_does_not_match()
    {
        // Arrange
        ParameterInfo parameter = typeof(ClassWithAttributedParameter).GetMethod("Method")!.GetParameters()[0];

        // Act / Assert
        parameter.HasAttributeInHierarchy<CustomParameterAttribute>(attribute =>
            attribute.Reason.Contains("Other")).Should().BeFalse();
    }

    [Fact]
    public void The_predicate_for_a_parameter_in_hierarchy_must_not_be_null()
    {
        // Arrange
        ParameterInfo parameter = typeof(ClassWithAttributedParameter).GetMethod("Method")!.GetParameters()[0];

        // Act
        var act = () => parameter.HasAttributeInHierarchy<CustomParameterAttribute>(null);

        // Assert
        act.Should().Throw<ArgumentNullException>().WithMessage("*predicate*");
    }

    public class GetAttribute
    {
        [Fact]
        public void Returns_null_when_the_parameter_has_no_matching_attribute()
        {
            // Arrange
            ParameterInfo parameter = typeof(ClassWithAttributedParameter).GetMethod("Method")!.GetParameters()[0];

            // Act
            var result = parameter.GetAttribute<CLSCompliantAttribute>();

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public void Returns_the_single_matching_attribute()
        {
            // Arrange
            ParameterInfo parameter = typeof(ClassWithAttributedParameter).GetMethod("Method")!.GetParameters()[0];

            // Act
            var result = parameter.GetAttribute<CustomParameterAttribute>();

            // Assert
            result.Should().NotBeNull();
            result.Reason.Should().Be("Specific reason");
        }

        [Fact]
        public void Returns_the_first_attribute_when_multiple_are_present()
        {
            // Arrange
            ParameterInfo parameter =
                typeof(ClassWithMultiplyAttributedParameter).GetMethod("Method")!.GetParameters()[0];

            // Act
            var result = parameter.GetAttribute<RepeatableParameterAttribute>();

            // Assert
            result.Should().BeEquivalentTo(new { Tag = "First" });
        }
    }

    public class GetMatchingAttributes
    {
        [Fact]
        public void Returns_an_empty_array_when_the_parameter_has_no_matching_attribute()
        {
            // Arrange
            ParameterInfo parameter = typeof(ClassWithAttributedParameter).GetMethod("Method")!.GetParameters()[0];

            // Act
            var result = parameter.GetMatchingAttributes<CLSCompliantAttribute>();

            // Assert
            result.Should().BeEmpty();
        }

        [Fact]
        public void Returns_the_single_matching_attribute()
        {
            // Arrange
            ParameterInfo parameter = typeof(ClassWithAttributedParameter).GetMethod("Method")!.GetParameters()[0];

            // Act
            var result = parameter.GetMatchingAttributes<CustomParameterAttribute>();

            // Assert
            result.Should().ContainSingle().Which.Reason.Should().Be("Specific reason");
        }

        [Fact]
        public void Returns_all_attributes_when_multiple_are_present()
        {
            // Arrange
            ParameterInfo parameter =
                typeof(ClassWithMultiplyAttributedParameter).GetMethod("Method")!.GetParameters()[0];

            // Act
            var result = parameter.GetMatchingAttributes<RepeatableParameterAttribute>();

            // Assert
            result.Should().HaveCount(2);
        }

        [Fact]
        public void Can_filter_the_matching_attributes_using_a_predicate()
        {
            // Arrange
            ParameterInfo parameter =
                typeof(ClassWithMultiplyAttributedParameter).GetMethod("Method")!.GetParameters()[0];

            // Act
            var result = parameter.GetMatchingAttributes<RepeatableParameterAttribute>(a => a.Tag == "First");

            // Assert
            result.Should().ContainSingle().Which.Tag.Should().Be("First");
        }

        [Fact]
        public void The_predicate_must_not_be_null()
        {
            // Arrange
            ParameterInfo parameter = typeof(ClassWithAttributedParameter).GetMethod("Method")!.GetParameters()[0];

            // Act
            var act = () => parameter.GetMatchingAttributes<CustomParameterAttribute>(null);

            // Assert
            act.Should().Throw<ArgumentNullException>().WithMessage("*predicate*");
        }
    }

    [AttributeUsage(AttributeTargets.Parameter, AllowMultiple = true)]
    private sealed class RepeatableParameterAttribute : Attribute
    {
        public RepeatableParameterAttribute(string tag)
        {
            Tag = tag;
        }

        public string Tag { get; }
    }

    private class ClassWithMultiplyAttributedParameter
    {
        public void Method(
            [RepeatableParameter("First")] [RepeatableParameter("Second")]
            string value)
        {
        }
    }

    [AttributeUsage(AttributeTargets.Parameter)]
    private sealed class CustomParameterAttribute : Attribute
    {
        public CustomParameterAttribute(string reason)
        {
            Reason = reason;
        }

        public string Reason { get; }
    }

    private class ClassWithAttributedParameter
    {
        public void Method([CustomParameter("Specific reason")] string value)
        {
        }
    }

    private class BaseClass
    {
        public virtual void Method([CustomParameter("Inherited reason")] string value)
        {
        }
    }

    private class DerivedClass : BaseClass
    {
        public override void Method(string value)
        {
        }
    }

    public class GetNullability
    {
        [Fact]
        public void A_non_nullable_reference_parameter_is_not_null()
        {
            // Arrange
            ParameterInfo parameter = typeof(ClassWithNullableParameters).GetMethod("Method")!.GetParameters()[0];

            // Act / Assert
            parameter.GetNullability().Should().Be(Nullability.NotNull);
        }

        [Fact]
        public void A_nullable_reference_parameter_is_nullable()
        {
            // Arrange
            ParameterInfo parameter = typeof(ClassWithNullableParameters).GetMethod("Method")!.GetParameters()[1];

            // Act / Assert
            parameter.GetNullability().Should().Be(Nullability.Nullable);
        }

        [Fact]
        public void A_value_type_parameter_is_not_null()
        {
            // Arrange
            ParameterInfo parameter = typeof(ClassWithNullableParameters).GetMethod("Method")!.GetParameters()[2];

            // Act / Assert
            parameter.GetNullability().Should().Be(Nullability.NotNull);
        }

        [Fact]
        public void A_nullable_value_type_parameter_is_nullable()
        {
            // Arrange
            ParameterInfo parameter = typeof(ClassWithNullableParameters).GetMethod("OtherMethod")!.GetParameters()[0];

            // Act / Assert
            parameter.GetNullability().Should().Be(Nullability.Nullable);
        }

        [Fact]
        public void A_non_nullable_generic_parameter_is_not_null()
        {
            // Arrange
            ParameterInfo parameter = typeof(ClassWithNullableParameters).GetMethod("OtherMethod")!.GetParameters()[1];

            // Act / Assert
            parameter.GetNullability().Should().Be(Nullability.NotNull);
        }

        [Fact]
        public void A_nullable_generic_parameter_is_nullable()
        {
            // Arrange
            ParameterInfo parameter = typeof(ClassWithNullableParameters).GetMethod("OtherMethod")!.GetParameters()[2];

            // Act / Assert
            parameter.GetNullability().Should().Be(Nullability.Nullable);
        }

        [Fact]
        public void A_parameter_compiled_without_a_nullable_context_is_unknown()
        {
            // Arrange
            ParameterInfo parameter = typeof(ClassWithoutNullableContext).GetMethod("Method")!.GetParameters()[0];

            // Act / Assert
            parameter.GetNullability().Should().Be(Nullability.Unknown);
        }
    }

    public class IsNullableReference
    {
        [Fact]
        public void A_nullable_reference_parameter_is_a_nullable_reference()
        {
            // Arrange
            ParameterInfo parameter = typeof(ClassWithNullableParameters).GetMethod("Method")!.GetParameters()[1];

            // Act / Assert
            parameter.IsNullableReference().Should().BeTrue();
        }

        [Fact]
        public void A_non_nullable_reference_parameter_is_not_a_nullable_reference()
        {
            // Arrange
            ParameterInfo parameter = typeof(ClassWithNullableParameters).GetMethod("Method")!.GetParameters()[0];

            // Act / Assert
            parameter.IsNullableReference().Should().BeFalse();
        }
    }

#nullable enable
    private class ClassWithNullableParameters
    {
        [UsedImplicitly]
        public void Method(string nonNullableString, string? nullableString, int nonNullableInt)
        {
        }

        [UsedImplicitly]
        public void OtherMethod(int? nullableInt, List<string> nonNullableList, List<string>? nullableList)
        {
        }
    }
#nullable disable

    private class ClassWithoutNullableContext
    {
        [UsedImplicitly]
        public void Method(string someString)
        {
        }
    }
}
