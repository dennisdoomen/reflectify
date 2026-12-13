using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
#if NET8_0_OR_GREATER
using System.Runtime.CompilerServices;
#endif
using FluentAssertions;
using Xunit;

namespace Reflectify.Specs;

public class TypeClassificationSpecs
{
    [Fact]
    public void A_static_class_is_recognized()
    {
        // Act
        bool result = typeof(Math).IsStaticClass();

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData(typeof(Stream))]
    [InlineData(typeof(string))]
    [InlineData(typeof(IDisposable))]
    [InlineData(typeof(int))]
    public void A_non_static_type_is_not_a_static_class(Type type)
    {
        // Act
        bool result = type.IsStaticClass();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void An_enum_marked_for_bitwise_combinations_is_recognized()
    {
        // Act
        bool result = typeof(AttributeTargets).IsFlagsEnum();

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData(typeof(DayOfWeek))]
    [InlineData(typeof(int))]
    public void An_unmarked_enum_or_non_enum_is_not_a_flags_enum(Type type)
    {
        // Act
        bool result = type.IsFlagsEnum();

        // Assert
        result.Should().BeFalse();
    }

#if NET8_0_OR_GREATER
    [Fact]
    public void An_inline_array_struct_is_recognized()
    {
        // Act
        bool result = typeof(InlineBuffer).IsInlineArray();

        // Assert
        result.Should().BeTrue();
    }
#endif

    [Theory]
    [InlineData(typeof(int[]))]
    [InlineData(typeof(DateTime))]
    public void A_regular_array_or_struct_is_not_an_inline_array(Type type)
    {
        // Act
        bool result = type.IsInlineArray();

        // Assert
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData(typeof(HashSet<int>))]
    [InlineData(typeof(ISet<>))]
#if NET8_0_OR_GREATER
    [InlineData(typeof(IReadOnlySet<int>))]
#endif
    public void Set_interfaces_and_their_implementations_are_recognized(Type type)
    {
        // Act
        bool result = type.IsSet();

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void A_list_is_not_a_set()
    {
        // Act
        bool result = typeof(List<int>).IsSet();

        // Assert
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData(typeof(IReadOnlyCollection<int>))]
    [InlineData(typeof(IReadOnlyList<>))]
    public void A_collection_with_only_read_only_interfaces_is_recognized(Type type)
    {
        // Act
        bool result = type.IsReadOnlyCollection();

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData(typeof(IEnumerable<int>))]
    [InlineData(typeof(List<int>))]
    [InlineData(typeof(ReadOnlyCollection<int>))]
    public void A_read_only_collection_requires_the_read_only_interface_and_no_mutable_interface(Type type)
    {
        // Act
        bool result = type.IsReadOnlyCollection();

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void The_compiler_generated_grouping_and_marker_types_are_recognized()
    {
        // Arrange
        Type grouping = typeof(ExtensionBlockFixture).GetNestedTypes(BindingFlags.Public).Single();
        Type marker = grouping.GetNestedTypes(BindingFlags.Public).Single();

        // Act
        Type[] recognizedTypes = new[] { grouping, marker }.Where(type => type.IsExtensionBlock()).ToArray();

        // Assert
        recognizedTypes.Should().Equal(grouping, marker);
    }

    [Theory]
    [InlineData(typeof(ExtensionBlockFixture))]
    [InlineData(typeof(ExtensionBlockFixture.OrdinaryNestedClass))]
    [InlineData(typeof(Enumerable))]
    public void Source_declared_extension_classes_and_nested_types_are_not_extension_blocks(Type type)
    {
        // Act
        bool result = type.IsExtensionBlock();

        // Assert
        result.Should().BeFalse();
    }

#if NET8_0_OR_GREATER
    [InlineArray(4)]
    private struct InlineBuffer
    {
        private int element;
    }
#endif
}

internal static class ExtensionBlockFixture
{
    extension<T>(IEnumerable<T> source)
    {
        public bool HasItems => source.Any();
    }

    internal static class OrdinaryNestedClass;
}
