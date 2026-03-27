using NUnit.Framework;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace functional_programming
{
    [TestFixture]
    internal class Tests
    {
        [Test]
        public void AddOne_ReturnsOneMoreThanInput()
        {
            int input = 3;
            int expected = 4;

            int result = Exercises001.AddOne(input);

            result.ShouldBe(expected);
        }

        [TestCase(2, 4)]
        [TestCase(3, 9)]
        [TestCase(5, 25)]
        [TestCase(-4, 16)]
        public void SquareIt_WorksForMultipleInputs(int input, int expected)
        {
            var result = Exercises001.SquareIt(input);
            result.ShouldBe(expected);
        }
    }
}
