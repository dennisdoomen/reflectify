using System;
using System.Linq.Expressions;
using System.Reflection;
using FluentAssertions;
using JetBrains.Annotations;
using Xunit;

namespace Reflectify.Specs;

public class ExpressionExtensionsSpecs
{
    public class GetMemberInfo
    {
        [Fact]
        public void Returns_the_selected_property()
        {
            // Arrange
            Expression<Func<Subject, string>> expression = s => s.Name;

            // Act
            MemberInfo member = expression.GetMemberInfo();

            // Assert
            member.Should().BeSameAs(typeof(Subject).GetProperty(nameof(Subject.Name)));
        }

        [Fact]
        public void Returns_the_selected_field()
        {
            // Arrange
            Expression<Func<Subject, int>> expression = s => s.Field;

            // Act
            MemberInfo member = expression.GetMemberInfo();

            // Assert
            member.Should().BeSameAs(typeof(Subject).GetField(nameof(Subject.Field)));
        }

        [Fact]
        public void A_value_type_member_selected_as_an_object_is_still_found()
        {
            // Arrange
            Expression<Func<Subject, object>> expression = s => s.Age;

            // Act
            MemberInfo member = expression.GetMemberInfo();

            // Assert
            member.Name.Should().Be(nameof(Subject.Age));
        }

        [Fact]
        public void A_nested_member_is_not_supported()
        {
            // Arrange
            Expression<Func<Subject, int>> expression = s => s.Name.Length;

            // Act
            Action act = () => expression.GetMemberInfo();

            // Assert
            act.Should().Throw<ArgumentException>().WithParameterName("expression");
        }

        [Fact]
        public void A_method_call_is_not_supported()
        {
            // Arrange
            Expression<Func<Subject, string>> expression = s => s.ToString();

            // Act
            Action act = () => expression.GetMemberInfo();

            // Assert
            act.Should().Throw<ArgumentException>().WithParameterName("expression");
        }

        [Fact]
        public void An_expression_is_required()
        {
            // Arrange
            Expression<Func<Subject, string>> expression = null;

            // Act
            Action act = () => expression.GetMemberInfo();

            // Assert
            act.Should().Throw<ArgumentNullException>().WithParameterName("expression");
        }
    }

    public class GetPropertyInfo
    {
        [Fact]
        public void Returns_the_selected_property()
        {
            // Arrange
            Expression<Func<Subject, int>> expression = s => s.Age;

            // Act
            PropertyInfo property = expression.GetPropertyInfo();

            // Assert
            property.Should().BeSameAs(typeof(Subject).GetProperty(nameof(Subject.Age)));
        }

        [Fact]
        public void A_field_is_not_a_property()
        {
            // Arrange
            Expression<Func<Subject, int>> expression = s => s.Field;

            // Act
            Action act = () => expression.GetPropertyInfo();

            // Assert
            act.Should().Throw<ArgumentException>().WithParameterName("expression");
        }
    }

    [UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
    private class Subject
    {
        public string Name { get; set; }

        public int Age { get; set; }

#pragma warning disable CS0649 // Only its metadata matters
        public int Field;
#pragma warning restore CS0649
    }
}
