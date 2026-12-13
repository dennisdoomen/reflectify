using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using FluentAssertions;
using JetBrains.Annotations;
using Xunit;

namespace Reflectify.Specs;

public class FieldInfoExtensionsSpecs
{
    public class BackedProperties
    {
        [Fact]
        public void A_generated_field_identifies_its_explicit_interface_property()
        {
            // Arrange
            PropertyInfo property = typeof(PropertyStorage).GetProperties(BindingFlags.NonPublic | BindingFlags.Instance)[0];
            FieldInfo field = typeof(PropertyStorage).GetField($"<{property.Name}>k__BackingField",
                BindingFlags.NonPublic | BindingFlags.Instance);

            // Act
            bool isBackingField = field.IsBackingField();
            PropertyInfo backedProperty = field.GetBackedProperty();

            // Assert
            isBackingField.Should().BeTrue();
            Assert.Equal(property, backedProperty);
            property.GetBackingField().Should().Be(field);
        }

        [Fact]
        public void A_static_field_identifies_the_property_that_uses_it()
        {
            // Arrange
            FieldInfo field = typeof(PropertyStorage).GetField("<Value>k__BackingField",
                BindingFlags.NonPublic | BindingFlags.Static);

            // Act
            PropertyInfo property = field.GetBackedProperty();

            // Assert
            Assert.Equal(typeof(PropertyStorage).GetProperty(nameof(PropertyStorage.Value)), property);
        }

        [Fact]
        public void Generated_storage_without_the_backing_field_name_is_not_a_property_backing_field()
        {
            // Arrange
            FieldInfo field = typeof(PropertyStorage).GetField("otherField", BindingFlags.NonPublic | BindingFlags.Instance);

            // Act
            bool isBackingField = field.IsBackingField();
            PropertyInfo backedProperty = field.GetBackedProperty();

            // Assert
            isBackingField.Should().BeFalse();
            backedProperty.Should().BeNull();
        }

        private interface IProperty
        {
            int Value { get; }
        }

        private class PropertyStorage : IProperty
        {
            [CompilerGenerated]
            private readonly int otherField = 1;

            public static int Value
            {
                get => field + 1;
                set;
            }

            int IProperty.Value { get; } = 1;

            public int Other => otherField;
        }
    }

    public class IsRequired
    {
        [Fact]
        public void A_required_field_is_required()
        {
            // Act
            FieldInfo field = typeof(ClassWithFields).GetField("RequiredField");

            // Assert
            field.IsRequired().Should().BeTrue();
        }

        [Fact]
        public void A_normal_field_is_not_required()
        {
            // Act
            FieldInfo field = typeof(ClassWithFields).GetField("NormalField");

            // Assert
            field.IsRequired().Should().BeFalse();
        }

#pragma warning disable CS0649 // Field is never assigned to - these fields exist only for reflection metadata purposes.
        private class ClassWithFields
        {
            public required string RequiredField;

            [UsedImplicitly]
            public string NormalField;
        }
#pragma warning restore CS0649
    }

    public class GetNullability
    {
        [Fact]
        public void A_non_nullable_reference_field_is_not_null()
        {
            // Act
            FieldInfo field = typeof(ClassWithNullableFields).GetField("NonNullableString");

            // Assert
            field.GetNullability().Should().Be(Nullability.NotNull);
        }

        [Fact]
        public void A_nullable_reference_field_is_nullable()
        {
            // Act
            FieldInfo field = typeof(ClassWithNullableFields).GetField("NullableString");

            // Assert
            field.GetNullability().Should().Be(Nullability.Nullable);
        }

        [Fact]
        public void A_value_type_field_is_not_null()
        {
            // Act
            FieldInfo field = typeof(ClassWithNullableFields).GetField("NonNullableInt");

            // Assert
            field.GetNullability().Should().Be(Nullability.NotNull);
        }

        [Fact]
        public void A_nullable_value_type_field_is_nullable()
        {
            // Act
            FieldInfo field = typeof(ClassWithNullableFields).GetField("NullableInt");

            // Assert
            field.GetNullability().Should().Be(Nullability.Nullable);
        }

        [Fact]
        public void A_non_nullable_generic_field_is_not_null()
        {
            // Act
            FieldInfo field = typeof(ClassWithNullableFields).GetField("NonNullableList");

            // Assert
            field.GetNullability().Should().Be(Nullability.NotNull);
        }

        [Fact]
        public void A_nullable_generic_field_is_nullable()
        {
            // Act
            FieldInfo field = typeof(ClassWithNullableFields).GetField("NullableList");

            // Assert
            field.GetNullability().Should().Be(Nullability.Nullable);
        }

        [Fact]
        public void A_field_compiled_without_a_nullable_context_is_unknown()
        {
            // Act
            FieldInfo field = typeof(ClassWithoutNullableContext).GetField("SomeString");

            // Assert
            field.GetNullability().Should().Be(Nullability.Unknown);
        }
    }

    public class IsNullableReference
    {
        [Fact]
        public void A_nullable_reference_field_is_a_nullable_reference()
        {
            // Act
            FieldInfo field = typeof(ClassWithNullableFields).GetField("NullableString");

            // Assert
            field.IsNullableReference().Should().BeTrue();
        }

        [Fact]
        public void A_non_nullable_reference_field_is_not_a_nullable_reference()
        {
            // Act
            FieldInfo field = typeof(ClassWithNullableFields).GetField("NonNullableString");

            // Assert
            field.IsNullableReference().Should().BeFalse();
        }
    }

#nullable enable
#pragma warning disable CS0649 // Field is never assigned to - these fields exist only for reflection metadata purposes.
    private class ClassWithNullableFields
    {
        [UsedImplicitly]
        public string NonNullableString = "";

        [UsedImplicitly]
        public string? NullableString;

        [UsedImplicitly]
        public int NonNullableInt;

        [UsedImplicitly]
        public int? NullableInt;

        [UsedImplicitly]
        public List<string> NonNullableList = new();

        [UsedImplicitly]
        public List<string>? NullableList;
    }
#pragma warning restore CS0649
#nullable disable

    private class ClassWithoutNullableContext
    {
        [UsedImplicitly]
#pragma warning disable CS0649 // Field is never assigned to - this field exists only for reflection metadata purposes.
        public string SomeString;
#pragma warning restore CS0649
    }
}
