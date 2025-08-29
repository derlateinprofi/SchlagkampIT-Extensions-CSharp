using Xunit;
using SchlagkampIT.Extensions;
using System;

namespace SchlagkampIT.Extensions.Tests.DataTypes
{
    public class DataTypesTests
    {
        [Fact]
        public void Truncate_TruncatesLongStrings()
        {
            var s = "HelloWorld";
            Assert.Equal("Hello", s.Truncate(5));
            Assert.Equal("Hi", "Hi".Truncate(5));
        }

        [Fact]
        public void TryParse_Works()
        {
            object v = "123";
            Assert.Equal(123, v.TryParse<int>(0));
            object n = null;
            Assert.Equal(0, n.TryParse<int>(0));
        }

        [Fact]
        public void IsNullOrDBNull_Works()
        {
            object n = null;
            Assert.True(n.IsNullOrDBNull());
            Assert.True(DBNull.Value.IsNullOrDBNull());
            Assert.False(1.IsNullOrDBNull());
        }
    }
}
