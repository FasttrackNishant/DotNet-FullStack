using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssertThatDemo
{
    [TestFixture]
    public class LoginTests
    {

        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void DoesNotEndWith()
        {
            StringAssert.DoesNotEndWith("x", "abc");
        }

        [Test]
        public void EndWith()
        {
            StringAssert.EndsWith("abc", "abc");
            StringAssert.EndsWith("abc", "123abc");
            StringAssert.StartsWith("ABC", "abc");
        }
        [Test]
        public void CaseInsersitiveCompare()
        {
            StringAssert.AreEqualIgnoringCase("name", "NAME");
        }


        //[Ignore("not interested")]
        [Test]
        public void ThatExaplem()
        {
            var sentence = "The good,the bad and the ugly";

            Assert.That(sentence, Is.Not.Null.And.Not.Empty);
            Assert.That(sentence, Is.EqualTo("The good,the bad and the ugly"));

            Assert.That(sentence, Does.StartWith("The good"));
            Assert.That(sentence, Does.Contain("the bad"));
            Assert.That(sentence, Does.EndWith("The ugly").IgnoreCase);

            //A second method of testing substring
            Assert.That(sentence, Contains.Substring("the bad"));
        }
    }
}
