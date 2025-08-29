using System.Data;
using Xunit;
using SchlagkampIT.Extensions;

namespace SchlagkampIT.Extensions.Tests.DataTableTests
{
    public class DataTableExtensionsTests
    {
        [Fact]
        public void AddColumnsAndGetValue_SetValue_HasRows()
        {
            var dt = new DataTable();
            dt.AddColumns("Id", "Name");
            var row = dt.NewRow();
            dt.Rows.Add(row);
            row.SetValue(0, 1);
            row.SetValue(1, "Alice");
            Assert.True(dt.HasRows());
            Assert.Equal(1, dt.GetValue<int>(0, "Id"));
            Assert.Equal("Alice", dt.GetValue<string>(0, "Name"));
            row.SetValue("Name", "Bob");
            Assert.Equal("Bob", dt.Rows[0].GetValue<string>("Name"));
        }
    }
}
