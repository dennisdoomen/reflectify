using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using FluentAssertions;
using FluentAssertions.Extensions;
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

    [Theory]
    [InlineData(nameof(ParameterDeclarations.VariadicArray), true)]
    [InlineData(nameof(ParameterDeclarations.OrdinaryArray), false)]
    [InlineData(nameof(ParameterDeclarations.OrdinaryCollection), false)]
    public void The_params_modifier_distinguishes_variadic_parameters_from_ordinary_parameters(string methodName, bool expected)
    {
        // Arrange
        ParameterInfo parameter = typeof(ParameterDeclarations).GetMethod(methodName)!.GetParameters()[0];

        // Act
        bool result = parameter.IsParams();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void A_variadic_collection_has_the_params_modifier()
    {
        // Arrange
        ParameterInfo parameter = CreateVariadicCollectionParameter();

        // Act
        bool result = parameter.IsParams();

        // Assert
        result.Should().BeTrue();
    }

    private static ParameterInfo CreateVariadicCollectionParameter()
    {
        // Emit the C# 13 marker without requiring a C# 13 compiler to build the tests.
        AssemblyBuilder assembly = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("VariadicCollection"),
            AssemblyBuilderAccess.Run);
        ModuleBuilder module = assembly.DefineDynamicModule("Test");
        TypeBuilder marker = module.DefineType("System.Runtime.CompilerServices.ParamCollectionAttribute",
            TypeAttributes.Sealed, typeof(Attribute));
        marker.DefineDefaultConstructor(MethodAttributes.Public);
        Type markerType = marker.CreateType()!;
        TypeBuilder fixture = module.DefineType("CollectionFixture");
        MethodBuilder method = fixture.DefineMethod("Accept", MethodAttributes.Public | MethodAttributes.Static,
            typeof(void), new[] { typeof(List<int>) });
        method.DefineParameter(1, ParameterAttributes.None, "values")
            .SetCustomAttribute(new CustomAttributeBuilder(markerType.GetConstructor(Type.EmptyTypes)!, Array.Empty<object>()));
        method.GetILGenerator().Emit(OpCodes.Ret);
        return fixture.CreateType()!.GetMethod("Accept")!.GetParameters()[0];
    }

    [Theory]
    [InlineData(nameof(ParameterDeclarations.InputByReference), true)]
    [InlineData(nameof(ParameterDeclarations.ReadOnlyByReference), true)]
    [InlineData(nameof(ParameterDeclarations.WritableByReference), false)]
    [InlineData(nameof(ParameterDeclarations.OutputByReference), false)]
    [InlineData(nameof(ParameterDeclarations.InteropInputByReference), false)]
    public void Only_in_and_readonly_references_are_read_only(string methodName, bool expected)
    {
        // Arrange
        ParameterInfo parameter = typeof(ParameterDeclarations).GetMethod(methodName)!.GetParameters()[0];

        // Act
        bool result = parameter.IsReadOnlyRef();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(nameof(ParameterDeclarations.ScopedByReference), true)]
    [InlineData(nameof(ParameterDeclarations.WritableByReference), false)]
    public void The_scoped_annotation_distinguishes_scoped_references(string methodName, bool expected)
    {
        // Arrange
        ParameterInfo parameter = typeof(ParameterDeclarations).GetMethod(methodName)!.GetParameters()[0];

        // Act
        bool result = parameter.IsScoped();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(nameof(ParameterDeclarations.WithIntegerDefault), 42)]
    [InlineData(nameof(ParameterDeclarations.WithNullDefault), null)]
    public void A_declared_default_is_present_even_if_it_is_null(string methodName, object expected)
    {
        // Arrange
        ParameterInfo parameter = typeof(ParameterDeclarations).GetMethod(methodName)!.GetParameters()[0];

        // Act
        bool found = parameter.TryGetDefaultValue(out object value);

        // Assert
        found.Should().BeTrue();
        value.Should().Be(expected);
    }

    [Fact]
    public void A_decimal_default_preserves_its_value_and_type()
    {
        // Arrange
        ParameterInfo parameter = typeof(ParameterDeclarations).GetMethod(nameof(ParameterDeclarations.WithDecimalDefault))!
            .GetParameters()[0];

        // Act
        bool found = parameter.TryGetDefaultValue(out object value);

        // Assert
        found.Should().BeTrue();
        value.Should().BeOfType<decimal>().Which.Should().Be(1.25m);
    }

    [Fact]
    public void A_date_default_is_returned_as_a_date()
    {
        // Arrange
        ParameterInfo parameter = typeof(ParameterDeclarations).GetMethod(nameof(ParameterDeclarations.WithDateDefault))!
            .GetParameters()[0];

        // Act
        bool found = parameter.TryGetDefaultValue(out object value);

        // Assert
        found.Should().BeTrue();
        value.Should().BeOfType<DateTime>().Which.Should().Be(1.January(2020));
    }

    [Theory]
    [InlineData(nameof(ParameterDeclarations.OrdinaryArray))]
    [InlineData(nameof(ParameterDeclarations.OptionalWithoutDefault))]
    public void A_parameter_without_a_default_reports_no_value(string methodName)
    {
        // Arrange
        ParameterInfo parameter = typeof(ParameterDeclarations).GetMethod(methodName)!.GetParameters()[0];

        // Act
        bool found = parameter.TryGetDefaultValue(out object value);

        // Assert
        found.Should().BeFalse();
        value.Should().BeNull();
    }

#pragma warning disable AV1553, AV1562 // The signatures supply the metadata under test.
    [UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
    private static class ParameterDeclarations
    {
        public static void VariadicArray(params int[] values)
        {
        }

        public static void OrdinaryArray(int[] values)
        {
        }

        public static void OrdinaryCollection(List<int> values)
        {
        }

        public static void InputByReference(in int value)
        {
        }

        public static void ReadOnlyByReference(ref readonly int value)
        {
        }

        public static void WritableByReference(ref int value)
        {
        }

        public static void OutputByReference(out int value) => value = 0;

        public static void InteropInputByReference([In] ref int value)
        {
        }

        public static void ScopedByReference(scoped ref int value)
        {
        }

        public static void WithIntegerDefault(int value = 42)
        {
        }

        public static void WithNullDefault(string value = null)
        {
        }

        public static void WithDecimalDefault(decimal value = 1.25m)
        {
        }

        public static void WithDateDefault([Optional, DateTimeConstant(637134336000000000)] DateTime value)
        {
        }

        public static void OptionalWithoutDefault([Optional] object value)
        {
        }
    }
#pragma warning restore AV1553, AV1562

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
