using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using FluentAssertions;
using JetBrains.Annotations;
using Xunit;

namespace Reflectify.Specs;

public class MethodInfoExtensionsSpecs
{
    [Theory]
    [InlineData(nameof(MethodShapes.Asynchronous), true)]
    [InlineData(nameof(MethodShapes.ReturnTask), false)]
    public void A_task_return_type_alone_does_not_make_a_method_async(string name, bool expected)
    {
        // Arrange
        MethodInfo method = typeof(MethodShapes).GetMethod(name);

        // Act
        bool result = method.IsAsync();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(nameof(MethodShapes.Iterate), true)]
    [InlineData(nameof(MethodShapes.ReturnSequence), false)]
#if NET8_0_OR_GREATER
    [InlineData(nameof(MethodShapes.IterateAsynchronously), true)]
#endif
    public void Returning_a_sequence_alone_does_not_make_a_method_an_iterator(string name, bool expected)
    {
        // Arrange
        MethodInfo method = typeof(MethodShapes).GetMethod(name);

        // Act
        bool result = method.IsIterator();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(typeof(Enumerable), nameof(Enumerable.AsEnumerable), true)]
    [InlineData(typeof(MethodShapes), nameof(MethodShapes.ReturnSequence), false)]
    public void A_static_method_is_not_necessarily_an_extension_method(Type declaringType, string name, bool expected)
    {
        // Arrange
        MethodInfo method = declaringType.GetMethod(name);

        // Act
        bool result = method.IsExtensionMethod();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(typeof(BaseMethods), nameof(BaseMethods.Describe), false)]
    [InlineData(typeof(DerivedMethods), nameof(BaseMethods.Describe), true)]
    [InlineData(typeof(DerivedMethods), nameof(BaseMethods.Format), false)]
    public void A_new_virtual_slot_does_not_override_a_base_method(Type type, string name, bool expected)
    {
        // Arrange
        MethodInfo method = type.GetMethod(name);

        // Act
        bool result = method.IsOverride();

        // Assert
        result.Should().Be(expected);
    }

    [UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
    private static class MethodShapes
    {
        public static async Task Asynchronous() => await Task.Yield();

        public static Task ReturnTask() => Task.CompletedTask;

        public static IEnumerable<int> Iterate()
        {
            yield return 1;
        }

        public static IEnumerable<int> ReturnSequence() => [1];

#if NET8_0_OR_GREATER
        public static async IAsyncEnumerable<int> IterateAsynchronously()
        {
            await Task.Yield();
            yield return 1;
        }
#endif
    }

    [UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
    private class BaseMethods
    {
        public virtual string Describe() => "base";

        public virtual string Format() => "base";
    }

    [UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
    private class DerivedMethods : BaseMethods
    {
        public override string Describe() => "override";

        public new virtual string Format() => "new";
    }

    public class GetFriendlyName
    {
        [Fact]
        public void A_generic_method_displays_type_parameters_and_parameter_declarations()
        {
            // Arrange
            MethodBase method = typeof(Customer).GetMethod(nameof(Customer.Find));

            // Act
            string name = method.GetFriendlyName();

            // Assert
            name.Should().Be("Find<T>(int id, string? name)");
        }

        [Fact]
        public void A_constructor_displays_the_type_name_without_clr_arity()
        {
            // Arrange
            MethodBase constructor = typeof(Customer<int>).GetConstructor([typeof(int)]);

            // Act
            string name = constructor.GetFriendlyName();

            // Assert
            name.Should().Be("Customer(int id)");
        }

#nullable enable annotations
        private sealed class Customer
        {
            [UsedImplicitly]
            public static T Find<T>(int id, string? name) => default;
        }
#nullable restore annotations

        private sealed class Customer<T>
        {
            [UsedImplicitly]
            public Customer(T id)
            {
            }
        }
    }

    public class IsExplicitlyImplemented
    {
        [Fact]
        public void A_method_that_is_only_reachable_through_the_interface_is_explicitly_implemented()
        {
            // Arrange
            MethodInfo method = typeof(ClassWithExplicitAndNormalMethod).GetMethod(
                $"{typeof(IInterfaceWithSingleMethod).FullName!.Replace("+", ".")}.InterfaceMethod",
                BindingFlags.Instance | BindingFlags.NonPublic);

            // Act
            bool isExplicitlyImplemented = method.IsExplicitlyImplemented();

            // Assert
            isExplicitlyImplemented.Should().BeTrue();
        }

        [Fact]
        public void A_method_that_implements_the_interface_implicitly_is_not_explicitly_implemented()
        {
            // Arrange
            MethodInfo method = typeof(ClassWithImplicitlyImplementedMethod).GetMethod("InterfaceMethod");

            // Act
            bool isExplicitlyImplemented = method.IsExplicitlyImplemented();

            // Assert
            isExplicitlyImplemented.Should().BeFalse();
        }

        [Fact]
        public void A_method_that_has_nothing_to_do_with_an_interface_is_not_explicitly_implemented()
        {
            // Arrange
            MethodInfo method = typeof(ClassWithExplicitAndNormalMethod).GetMethod("NormalMethod");

            // Act
            bool isExplicitlyImplemented = method.IsExplicitlyImplemented();

            // Assert
            isExplicitlyImplemented.Should().BeFalse();
        }

        [Fact]
        public void The_declaration_on_the_interface_itself_is_not_explicitly_implemented()
        {
            // Arrange
            MethodInfo method = typeof(IInterfaceWithSingleMethod).GetMethod("InterfaceMethod");

            // Act
            bool isExplicitlyImplemented = method.IsExplicitlyImplemented();

            // Assert
            isExplicitlyImplemented.Should().BeFalse();
        }

        private interface IInterfaceWithSingleMethod
        {
            [UsedImplicitly]
            string InterfaceMethod();
        }

        private sealed class ClassWithExplicitAndNormalMethod : IInterfaceWithSingleMethod
        {
            string IInterfaceWithSingleMethod.InterfaceMethod() => "explicit";

            [UsedImplicitly]
            public string NormalMethod() => "normal";
        }

        private sealed class ClassWithImplicitlyImplementedMethod : IInterfaceWithSingleMethod
        {
            public string InterfaceMethod() => "implicit";
        }
    }
}
