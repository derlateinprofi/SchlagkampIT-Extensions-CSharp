using System.Data;
using Xunit;
using SchlagkampIT.Extensions;

namespace SchlagkampIT.Extensions.Tests.DataReaderTests
{
    public class DataReaderExtensionsTests
    {
        [Fact]
        public void GetValue_ByOrdinal_And_ByName_Works()
        {
            var dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Rows.Add(1, "Alice");
            using (var reader = dt.CreateDataReader())
            {
                Assert.True(reader.Read());
                Assert.Equal(1, reader.GetValue<int>(0, 0));
                Assert.Equal("Alice", reader.GetValue<string>("Name", null));
            }
        }
    }
}
