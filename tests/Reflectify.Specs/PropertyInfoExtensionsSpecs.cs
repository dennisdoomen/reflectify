using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
#if NET8_0_OR_GREATER
using System.Text.Json.Serialization;
#endif
using FluentAssertions;
using JetBrains.Annotations;
using Xunit;

namespace Reflectify.Specs;

public class PropertyInfoExtensionsSpecs
{
    public class GetSerializedName
    {
#if NET8_0_OR_GREATER
        [Fact]
        public void Returns_the_json_property_name_when_specified()
        {
            // Arrange
            PropertyInfo property = typeof(ClassWithJsonPropertyName).GetProperty(nameof(ClassWithJsonPropertyName.Name));

            // Act
            string result = property.GetSerializedName();

            // Assert
            result.Should().Be("displayName");
        }

        private sealed class ClassWithJsonPropertyName
        {
            [JsonPropertyName("displayName")]
            public string Name { get; set; }
        }
#endif

        [Fact]
        public void Returns_the_property_name_when_no_serializer_name_is_specified()
        {
            // Arrange
            PropertyInfo property = typeof(ClassWithDefaultName).GetProperty(nameof(ClassWithDefaultName.Name));

            // Act
            string result = property.GetSerializedName();

            // Assert
            result.Should().Be(nameof(ClassWithDefaultName.Name));
        }

        private sealed class ClassWithDefaultName
        {
            public string Name { get; set; }
        }

        [Fact]
        public void Ignores_attributes_that_do_not_specify_a_serializer_name()
        {
            // Arrange
            PropertyInfo property = typeof(ClassWithUnrelatedAttribute).GetProperty(nameof(ClassWithUnrelatedAttribute.Name));

            // Act
            string result = property.GetSerializedName();

            // Assert
            result.Should().Be(nameof(ClassWithUnrelatedAttribute.Name));
        }

        private sealed class ClassWithUnrelatedAttribute
        {
            [Description("Not a serializer name")]
            public string Name { get; set; }
        }
    }

    [Theory]
    [InlineData(typeof(BaseAccessors), nameof(BaseAccessors.Value), AccessorFlags.Virtual)]
    [InlineData(typeof(DerivedAccessors), nameof(BaseAccessors.Value), AccessorFlags.Virtual | AccessorFlags.Override)]
    [InlineData(typeof(BaseAccessors), nameof(BaseAccessors.WriteOnly), AccessorFlags.Static)]
    public void A_property_is_classified_by_its_available_accessors(Type type, string name, AccessorFlags expected)
    {
        // Arrange
        PropertyInfo property = type.GetProperty(name);

        // Act
        var result = (property.IsVirtual(), property.IsStatic(), property.IsOverride());

        // Assert
        result.Should().Be((expected.HasFlag(AccessorFlags.Virtual), expected.HasFlag(AccessorFlags.Static),
            expected.HasFlag(AccessorFlags.Override)));
    }

    [UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
    private class BaseAccessors
    {
        public virtual int Value => 1;

        public static int WriteOnly
        {
            set { }
        }
    }

    [UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
    private sealed class DerivedAccessors : BaseAccessors
    {
        public sealed override int Value => 2;
    }

    public class BackingFields
    {
        [Theory]
        [InlineData(nameof(PropertyStorage.Value))]
        [InlineData(nameof(PropertyStorage.ReadOnly))]
        [InlineData(nameof(PropertyStorage.StaticValue))]
        public void Auto_properties_have_compiler_generated_storage(string propertyName)
        {
            // Arrange
            PropertyInfo property = typeof(PropertyStorage).GetProperty(propertyName);

            // Act
            bool isAutoProperty = property.IsAutoProperty();
            FieldInfo backingField = property.GetBackingField();

            // Assert
            isAutoProperty.Should().BeTrue();
            backingField.Should().Be(typeof(PropertyStorage).GetField($"<{propertyName}>k__BackingField",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static));
        }

        [Fact]
        public void An_inherited_auto_property_uses_the_field_on_its_declaring_type()
        {
            // Arrange
            PropertyInfo property = typeof(InheritedStorage).GetProperty(nameof(PropertyStorage.Value));

            // Act
            FieldInfo backingField = property.GetBackingField();

            // Assert
            backingField.Should().Be(typeof(PropertyStorage).GetField("<Value>k__BackingField",
                BindingFlags.NonPublic | BindingFlags.Instance));
        }

        [Theory]
        [InlineData(nameof(PropertyStorage.CustomGetter))]
        [InlineData(nameof(PropertyStorage.CustomSetter))]
        public void A_property_using_field_with_a_custom_accessor_has_storage_but_is_not_auto(string propertyName)
        {
            // Arrange
            PropertyInfo property = typeof(PropertyStorage).GetProperty(propertyName);

            // Act
            bool isAutoProperty = property.IsAutoProperty();
            FieldInfo backingField = property.GetBackingField();

            // Assert
            isAutoProperty.Should().BeFalse();
            backingField.Should().Be(typeof(PropertyStorage).GetField($"<{propertyName}>k__BackingField",
                BindingFlags.NonPublic | BindingFlags.Instance));
            backingField.Should().NotBeNull();
        }

        [Theory]
        [InlineData(nameof(PropertyStorage.Computed))]
        [InlineData("Item")]
        public void Computed_properties_and_indexers_have_no_backing_field(string propertyName)
        {
            // Arrange
            PropertyInfo property = typeof(PropertyStorage).GetProperty(propertyName);

            // Act
            bool isAutoProperty = property.IsAutoProperty();
            FieldInfo backingField = property.GetBackingField();

            // Assert
            isAutoProperty.Should().BeFalse();
            backingField.Should().BeNull();
        }

        private class PropertyStorage
        {
            public int Value { get; private set; }

            public int ReadOnly { get; } = 1;

            public static int StaticValue { get; set; }

            public int CustomGetter
            {
                get => field + 1;
                set;
            }

            public int CustomSetter
            {
                get;
                set => field = value + 1;
            }

            public int Computed => Value + 1;

            public int this[int index] => index;
        }

        private class InheritedStorage : PropertyStorage;
    }

    public class GetFriendlyName
    {
        [Fact]
        public void A_property_is_qualified_by_its_declaring_type()
        {
            // Arrange
            PropertyInfo property = typeof(Customer).GetProperty(nameof(Customer.Name));

            // Act
            string name = property.GetFriendlyName();

            // Assert
            name.Should().Be("PropertyInfoExtensionsSpecs.GetFriendlyName.Customer.Name");
        }

        [Fact]
        public void An_indexer_displays_its_parameters_instead_of_its_metadata_name()
        {
            // Arrange
            PropertyInfo property = typeof(Customer).GetProperty("Item");

            // Act
            string name = property.GetFriendlyName();

            // Assert
            name.Should().Be("this[int index, string? name]");
        }

#nullable enable annotations
        private sealed class Customer
        {
            [UsedImplicitly]
            public string Name => "";

            public string this[int index, string? name] => "";
        }
#nullable restore annotations
    }

    public class IsIndexer
    {
        [Fact]
        public void Can_determine_a_property_is_an_indexer()
        {
            // Act
            var indexer = typeof(ClassWithIndexer).GetProperty("Item");

            // Assert
            indexer.IsIndexer().Should().BeTrue();
        }

        [Fact]
        public void Can_determine_a_property_is_not_an_indexer()
        {
            // Act
            var indexer = typeof(ClassWithIndexer).GetProperty("Foo");

            // Assert
            indexer.IsIndexer().Should().BeFalse();
        }

        private sealed class ClassWithIndexer
        {
            [UsedImplicitly]
            public object Foo { get; set; }

            public string this[int n] => n.ToString(CultureInfo.InvariantCulture);
        }
    }

    public class IsExplicitlyImplemented
    {
        [Fact]
        public void An_explicitly_implemented_property_is_explicitly_implemented()
        {
            // Act
            PropertyInfo property = typeof(ClassWithExplicitProperty)
                .GetProperty($"{typeof(IWithProperty).FullName!.Replace("+", ".")}.Value",
                    BindingFlags.NonPublic | BindingFlags.Instance);

            // Assert
            property.IsExplicitlyImplemented().Should().BeTrue();
        }

        [Fact]
        public void A_normal_property_is_not_explicitly_implemented()
        {
            // Act
            PropertyInfo property = typeof(ClassWithExplicitProperty).GetProperty("NormalProperty");

            // Assert
            property.IsExplicitlyImplemented().Should().BeFalse();
        }

        private interface IWithProperty
        {
            [UsedImplicitly]
            string Value { get; }
        }

        private class ClassWithExplicitProperty : IWithProperty
        {
            [UsedImplicitly]
            public string NormalProperty { get; set; }

            string IWithProperty.Value => "explicit";
        }
    }

    public class IsPublic
    {
        [Fact]
        public void A_property_with_a_public_getter_is_public()
        {
            // Act
            PropertyInfo property = typeof(ClassWithVariousProperties).GetProperty(
                "PublicProperty", BindingFlags.Public | BindingFlags.Instance);

            // Assert
            property.IsPublic().Should().BeTrue();
        }

        [Fact]
        public void A_property_with_only_a_public_setter_is_public()
        {
            // Act
            PropertyInfo property = typeof(ClassWithVariousProperties).GetProperty(
                "SetterOnlyProperty", BindingFlags.Public | BindingFlags.Instance);

            // Assert
            property.IsPublic().Should().BeTrue();
        }

        [Fact]
        public void An_internal_property_is_not_public()
        {
            // Act
            PropertyInfo property = typeof(ClassWithVariousProperties).GetProperty(
                "InternalProperty", BindingFlags.NonPublic | BindingFlags.Instance);

            // Assert
            property.IsPublic().Should().BeFalse();
        }
    }

    public class IsInternal
    {
        [Fact]
        public void An_internal_property_is_internal()
        {
            // Act
            PropertyInfo property = typeof(ClassWithVariousProperties).GetProperty(
                "InternalProperty", BindingFlags.NonPublic | BindingFlags.Instance);

            // Assert
            property.IsInternal().Should().BeTrue();
        }

        [Fact]
        public void A_protected_internal_property_is_internal()
        {
            // Act
            PropertyInfo property = typeof(ClassWithVariousProperties).GetProperty(
                "ProtectedInternalProperty", BindingFlags.NonPublic | BindingFlags.Instance);

            // Assert
            property.IsInternal().Should().BeTrue();
        }

        [Fact]
        public void A_public_property_is_not_internal()
        {
            // Act
            PropertyInfo property = typeof(ClassWithVariousProperties).GetProperty(
                "PublicProperty", BindingFlags.Public | BindingFlags.Instance);

            // Assert
            property.IsInternal().Should().BeFalse();
        }
    }

    public class IsProtected
    {
        [Fact]
        public void A_protected_property_is_protected()
        {
            // Act
            PropertyInfo property = typeof(ClassWithVariousProperties).GetProperty(
                "ProtectedProperty", BindingFlags.NonPublic | BindingFlags.Instance);

            // Assert
            property.IsProtected().Should().BeTrue();
        }

        [Fact]
        public void A_protected_internal_property_is_not_protected()
        {
            // Act
            PropertyInfo property = typeof(ClassWithVariousProperties).GetProperty(
                "ProtectedInternalProperty", BindingFlags.NonPublic | BindingFlags.Instance);

            // Assert
            property.IsProtected().Should().BeFalse();
        }

        [Fact]
        public void A_public_property_is_not_protected()
        {
            // Act
            PropertyInfo property = typeof(ClassWithVariousProperties).GetProperty(
                "PublicProperty", BindingFlags.Public | BindingFlags.Instance);

            // Assert
            property.IsProtected().Should().BeFalse();
        }

        [Fact]
        public void A_property_with_a_protected_getter_is_protected()
        {
            // Act
            PropertyInfo property = typeof(ClassWithVariousProperties).GetProperty(
                "ProtectedGetterProperty", BindingFlags.Public | BindingFlags.Instance);

            // Assert
            property.IsProtected().Should().BeTrue();
        }
    }

    public class IsPrivate
    {
        [Fact]
        public void A_private_property_is_private()
        {
            // Act
            PropertyInfo property = typeof(ClassWithVariousProperties).GetProperty(
                "PrivateProperty", BindingFlags.NonPublic | BindingFlags.Instance);

            // Assert
            property.IsPrivate().Should().BeTrue();
        }

        [Fact]
        public void An_internal_property_is_not_private()
        {
            // Act
            PropertyInfo property = typeof(ClassWithVariousProperties).GetProperty(
                "InternalProperty", BindingFlags.NonPublic | BindingFlags.Instance);

            // Assert
            property.IsPrivate().Should().BeFalse();
        }

        [Fact]
        public void A_public_property_is_not_private()
        {
            // Act
            PropertyInfo property = typeof(ClassWithVariousProperties).GetProperty(
                "PublicProperty", BindingFlags.Public | BindingFlags.Instance);

            // Assert
            property.IsPrivate().Should().BeFalse();
        }

        [Fact]
        public void A_property_with_a_private_setter_is_private()
        {
            // Act
            PropertyInfo property = typeof(ClassWithVariousProperties).GetProperty(
                "PrivateSetterProperty", BindingFlags.Public | BindingFlags.Instance);

            // Assert
            property.IsPrivate().Should().BeTrue();
        }

        [Fact]
        public void A_protected_internal_property_is_not_private()
        {
            // Act
            PropertyInfo property = typeof(ClassWithVariousProperties).GetProperty(
                "ProtectedInternalProperty", BindingFlags.NonPublic | BindingFlags.Instance);

            // Assert
            property.IsPrivate().Should().BeFalse();
        }
    }

    public class IsAbstract
    {
        [Fact]
        public void An_abstract_property_is_abstract()
        {
            // Act
            PropertyInfo property = typeof(AbstractClassWithProperty).GetProperty("AbstractProperty");

            // Assert
            property.IsAbstract().Should().BeTrue();
        }

        [Fact]
        public void A_concrete_property_is_not_abstract()
        {
            // Act
            PropertyInfo property = typeof(ClassWithVariousProperties).GetProperty(
                "PublicProperty", BindingFlags.Public | BindingFlags.Instance);

            // Assert
            property.IsAbstract().Should().BeFalse();
        }

        [Fact]
        public void An_overridden_property_is_not_abstract()
        {
            // Act
            PropertyInfo property = typeof(ConcreteClassWithProperty).GetProperty("AbstractProperty");

            // Assert
            property.IsAbstract().Should().BeFalse();
        }

        private abstract class AbstractClassWithProperty
        {
            [UsedImplicitly]
            public abstract string AbstractProperty { get; set; }
        }

        private sealed class ConcreteClassWithProperty : AbstractClassWithProperty
        {
            public override string AbstractProperty { get; set; }
        }
    }

    public class IsInitOnly
    {
        [Fact]
        public void An_init_only_property_is_init_only()
        {
            // Act
            PropertyInfo property = typeof(ClassWithInitAndNormalProperties).GetProperty("InitOnlyProperty");

            // Assert
            property.IsInitOnly().Should().BeTrue();
        }

        [Fact]
        public void A_normal_settable_property_is_not_init_only()
        {
            // Act
            PropertyInfo property = typeof(ClassWithInitAndNormalProperties).GetProperty("SettableProperty");

            // Assert
            property.IsInitOnly().Should().BeFalse();
        }

        [Fact]
        public void A_get_only_property_is_not_init_only()
        {
            // Act
            PropertyInfo property = typeof(ClassWithInitAndNormalProperties).GetProperty("GetOnlyProperty");

            // Assert
            property.IsInitOnly().Should().BeFalse();
        }
    }

    public class IsRequired
    {
        [Fact]
        public void A_required_property_is_required()
        {
            // Act
            PropertyInfo property = typeof(ClassWithRequiredProperty).GetProperty("RequiredProperty");

            // Assert
            property.IsRequired().Should().BeTrue();
        }

        [Fact]
        public void A_normal_property_is_not_required()
        {
            // Act
            PropertyInfo property = typeof(ClassWithRequiredProperty).GetProperty("NormalProperty");

            // Assert
            property.IsRequired().Should().BeFalse();
        }

        private class ClassWithRequiredProperty
        {
            [UsedImplicitly]
            public required string RequiredProperty { get; set; }

            [UsedImplicitly]
            public string NormalProperty { get; set; }
        }
    }

    public class IsWritable
    {
        [Fact]
        public void A_settable_property_is_writable()
        {
            // Act
            PropertyInfo property = typeof(ClassWithInitAndNormalProperties).GetProperty("SettableProperty");

            // Assert
            property.IsWritable().Should().BeTrue();
        }

        [Fact]
        public void An_init_only_property_is_not_writable()
        {
            // Act
            PropertyInfo property = typeof(ClassWithInitAndNormalProperties).GetProperty("InitOnlyProperty");

            // Assert
            property.IsWritable().Should().BeFalse();
        }

        [Fact]
        public void A_get_only_property_is_not_writable()
        {
            // Act
            PropertyInfo property = typeof(ClassWithInitAndNormalProperties).GetProperty("GetOnlyProperty");

            // Assert
            property.IsWritable().Should().BeFalse();
        }
    }

    private class ClassWithInitAndNormalProperties
    {
        [UsedImplicitly]
        public string InitOnlyProperty { get; init; }

        [UsedImplicitly]
        public string SettableProperty { get; set; }

        [UsedImplicitly]
        public string GetOnlyProperty { get; }
    }

    public class GetNullability
    {
        [Fact]
        public void A_non_nullable_reference_property_is_not_null()
        {
            // Act
            PropertyInfo property = typeof(ClassWithNullableProperties).GetProperty("NonNullableString");

            // Assert
            property.GetNullability().Should().Be(Nullability.NotNull);
        }

        [Fact]
        public void A_nullable_reference_property_is_nullable()
        {
            // Act
            PropertyInfo property = typeof(ClassWithNullableProperties).GetProperty("NullableString");

            // Assert
            property.GetNullability().Should().Be(Nullability.Nullable);
        }

        [Fact]
        public void A_value_type_property_is_not_null()
        {
            // Act
            PropertyInfo property = typeof(ClassWithNullableProperties).GetProperty("NonNullableInt");

            // Assert
            property.GetNullability().Should().Be(Nullability.NotNull);
        }

        [Fact]
        public void A_nullable_value_type_property_is_nullable()
        {
            // Act
            PropertyInfo property = typeof(ClassWithNullableProperties).GetProperty("NullableInt");

            // Assert
            property.GetNullability().Should().Be(Nullability.Nullable);
        }

        [Fact]
        public void A_non_nullable_generic_property_is_not_null()
        {
            // Act
            PropertyInfo property = typeof(ClassWithNullableProperties).GetProperty("NonNullableList");

            // Assert
            property.GetNullability().Should().Be(Nullability.NotNull);
        }

        [Fact]
        public void A_nullable_generic_property_is_nullable()
        {
            // Act
            PropertyInfo property = typeof(ClassWithNullableProperties).GetProperty("NullableList");

            // Assert
            property.GetNullability().Should().Be(Nullability.Nullable);
        }

        [Fact]
        public void A_property_compiled_without_a_nullable_context_is_unknown()
        {
            // Act
            PropertyInfo property = typeof(ClassWithoutNullableContext).GetProperty("SomeString");

            // Assert
            property.GetNullability().Should().Be(Nullability.Unknown);
        }
    }

    public class IsNullableReference
    {
        [Fact]
        public void A_nullable_reference_property_is_a_nullable_reference()
        {
            // Act
            PropertyInfo property = typeof(ClassWithNullableProperties).GetProperty("NullableString");

            // Assert
            property.IsNullableReference().Should().BeTrue();
        }

        [Fact]
        public void A_non_nullable_reference_property_is_not_a_nullable_reference()
        {
            // Act
            PropertyInfo property = typeof(ClassWithNullableProperties).GetProperty("NonNullableString");

            // Assert
            property.IsNullableReference().Should().BeFalse();
        }
    }

    private class ClassWithVariousProperties
    {
        [UsedImplicitly]
        public string PublicProperty { get; set; }

        [UsedImplicitly]
        public string SetterOnlyProperty { private get; set; }

        [UsedImplicitly]
        internal string InternalProperty { get; set; }

        [UsedImplicitly]
        protected internal string ProtectedInternalProperty { get; set; }

        [UsedImplicitly]
        protected string ProtectedProperty { get; set; }

        [UsedImplicitly]
        private string PrivateProperty { get; set; }

        [UsedImplicitly]
        public string ProtectedGetterProperty { protected get; set; }

        [UsedImplicitly]
        public string PrivateSetterProperty { get; private set; }
    }

#nullable enable
    private class ClassWithNullableProperties
    {
        [UsedImplicitly]
        public string NonNullableString { get; set; } = "";

        [UsedImplicitly]
        public string? NullableString { get; set; }

        [UsedImplicitly]
        public int NonNullableInt { get; set; }

        [UsedImplicitly]
        public int? NullableInt { get; set; }

        [UsedImplicitly]
        public List<string> NonNullableList { get; set; } = new();

        [UsedImplicitly]
        public List<string>? NullableList { get; set; }
    }
#nullable disable

    private class ClassWithoutNullableContext
    {
        [UsedImplicitly]
        public string SomeString { get; set; }
    }
}
