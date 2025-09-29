using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Nop.Core.Domain.Logging;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Services.Tasks;

namespace Nop.Services.Logging
{
    public class InsertLogTask: IScheduleTask
    {
        private readonly IRepository<Log> _logRepository;
        private readonly INopFileProvider _fileProvider;
        
        public InsertLogTask(IRepository<Log> logRepository,
            INopFileProvider fileProvider)
        {
            _logRepository = logRepository;
            _fileProvider = fileProvider;
        }

        
        public void Execute()
        {
            
            var dir = _fileProvider.MapPath("~/App_Data/LogQueue");

            foreach (var filePath in _fileProvider.GetFiles(dir))
            {
                var log = JsonSerializer.Deserialize<Log>(_fileProvider.ReadAllText(filePath, Encoding.UTF8));
                _logRepository.Insert(log);
                
                _fileProvider.DeleteFile(filePath);
            }
            
            //_logRepository.Insert(log);

        }
    }
}