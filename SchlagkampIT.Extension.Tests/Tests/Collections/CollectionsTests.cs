using System.Collections.Generic;
using Xunit;
using SchlagkampIT.Extensions;

namespace SchlagkampIT.Extensions.Tests.Collections
{
    public class CollectionsTests
    {
        [Fact]
        public void GetValue_ReturnsValue_WhenKeyExists()
        {
            var dict = new Dictionary<string, object>{{"a", 123}};
            var val = dict.GetValue<int>("a", 0);
            Assert.Equal(123, val);
        }

        [Fact]
        public void GetValue_ReturnsDefault_WhenMissing()
        {
            var dict = new Dictionary<string, object>();
            var val = dict.GetValue<int>("missing", 5);
            Assert.Equal(5, val);
        }

        [Fact]
        public void TryAddAndRemove_WorksAsExpected()
        {
            var list = new List<int>();
            Assert.True(list.TryAdd(1));
            Assert.False(list.TryAdd(1));
            Assert.True(list.TryRemove(1));
            Assert.False(list.TryRemove(1));
        }
    }
}
