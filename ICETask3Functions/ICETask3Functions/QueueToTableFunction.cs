using Azure;
using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ICETask3Functions
{
    // Entity definition for the Table row
    public class MyTableEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = default!;
        public string RowKey { get; set; } = default!;
        public string Text { get; set; } = default!;
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }
    public class QueueToTableFunction
    {

        private readonly ILogger<QueueToTableFunction> _logger;

        public QueueToTableFunction(ILogger<QueueToTableFunction> logger)
        {
            _logger = logger;
        }

        // Function: triggered by messages on the "table-items" queue
        // Each message gets written to the "OutputTable" table
        [Function("QueueToTableFunction")]
        [TableOutput("OutputTable", Connection = "AzureWebJobsStorage")]
        public MyTableEntity Run(
            [QueueTrigger("table-items", Connection = "AzureWebJobsStorage")] string queueMessage)
        {
            _logger.LogInformation($"Queue trigger received message: {queueMessage}");

            return new MyTableEntity
            {
                PartitionKey = "queue",
                RowKey = Guid.NewGuid().ToString(),
                Text = queueMessage
            };
        }
    }
}
