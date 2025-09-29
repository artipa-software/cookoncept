// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.ScheduleTasks.ScheduleTaskManager
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Core.Domain.Tasks;
using Nop.Services.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace ZAccount.Nop.Common.ScheduleTasks
{
  public class ScheduleTaskManager : IScheduleTaskManager
  {
    private readonly IList<IScheduleTaskRegistrar> _scheduleTaskRegistrars;
    private readonly IScheduleTaskService _scheduleTaskService;
    private bool _registerPluginExecuted;

    public ScheduleTaskManager(
      IList<IScheduleTaskRegistrar> scheduleTaskRegistrars,
      IScheduleTaskService scheduleTaskService)
    {
      this._scheduleTaskRegistrars = scheduleTaskRegistrars;
      this._scheduleTaskService = scheduleTaskService;
    }

    public void RegisterPluginScheduleTasks()
    {
      if (this._registerPluginExecuted)
        return;
      this.RegisterTasks(this._scheduleTaskRegistrars.SelectMany<IScheduleTaskRegistrar, (ScheduleTask, bool)>((Func<IScheduleTaskRegistrar, IEnumerable<(ScheduleTask, bool)>>) (x => x.GetTasksToRegister())).ToList<(ScheduleTask, bool)>());
      this._registerPluginExecuted = true;
    }

    public void RegisterPluginScheduleTasks(string registrarTypeNamespace)
    {
      this.RegisterTasks(this._scheduleTaskRegistrars.Where<IScheduleTaskRegistrar>((Func<IScheduleTaskRegistrar, bool>) (x =>
      {
        string str = x.GetType().Namespace;
        return str != null && str.StartsWith(registrarTypeNamespace, StringComparison.InvariantCultureIgnoreCase);
      })).SelectMany<IScheduleTaskRegistrar, (ScheduleTask, bool)>((Func<IScheduleTaskRegistrar, IEnumerable<(ScheduleTask, bool)>>) (x => x.GetTasksToRegister())).ToList<(ScheduleTask, bool)>());
    }

    private void RegisterTasks(
      List<(ScheduleTask task, bool runAfterStartup)> tasksToRegister)
    {
      HashSet<string> alreadyRegisteredTypes = new HashSet<string>(this._scheduleTaskService.GetAllTasks(true).Select<ScheduleTask, string>((Func<ScheduleTask, string>) (x => x.Type)));
      List<(ScheduleTask, bool)> list = tasksToRegister.Where<(ScheduleTask, bool)>((Func<(ScheduleTask, bool), bool>) (x => !alreadyRegisteredTypes.Contains(x.task.Type))).ToList<(ScheduleTask, bool)>();
      list.ForEach((Action<(ScheduleTask, bool)>) (x => this._scheduleTaskService.InsertTask(x.task)));
      tasksToRegister.Except<(ScheduleTask, bool)>((IEnumerable<(ScheduleTask, bool)>) list).Where<(ScheduleTask, bool)>((Func<(ScheduleTask, bool), bool>) (x => x.runAfterStartup)).Select<(ScheduleTask, bool), ScheduleTask>((Func<(ScheduleTask, bool), ScheduleTask>) (x => x.task)).ToList<ScheduleTask>().ForEach((Action<ScheduleTask>) (x =>
      {
        ScheduleTask taskByType = this._scheduleTaskService.GetTaskByType(x.Type);
        taskByType.LastStartUtc = new DateTime?(DateTime.UtcNow.AddSeconds((double) -taskByType.Seconds));
        this._scheduleTaskService.UpdateTask(taskByType);
      }));
    }

    public void UnregisterPluginScheduleTasks(string registrarTypeNamespace)
    {
      this.UnregisterTasks((IList<ScheduleTask>) this._scheduleTaskRegistrars.Where<IScheduleTaskRegistrar>((Func<IScheduleTaskRegistrar, bool>) (x =>
      {
        string str = x.GetType().Namespace;
        return str != null && str.StartsWith(registrarTypeNamespace, StringComparison.InvariantCultureIgnoreCase);
      })).SelectMany<IScheduleTaskRegistrar, ScheduleTask>((Func<IScheduleTaskRegistrar, IEnumerable<ScheduleTask>>) (x => x.GetTasksToRegister().Select<(ScheduleTask, bool), ScheduleTask>((Func<(ScheduleTask, bool), ScheduleTask>) (y => y.task)))).ToList<ScheduleTask>());
    }

    private void UnregisterTasks(IList<ScheduleTask> tasksToUnregister)
    {
      this._scheduleTaskService.GetAllTasks(true).Join<ScheduleTask, ScheduleTask, string, ScheduleTask>((IEnumerable<ScheduleTask>) tasksToUnregister, (Func<ScheduleTask, string>) (e => e.Type), (Func<ScheduleTask, string>) (u => u.Type), (Func<ScheduleTask, ScheduleTask, ScheduleTask>) ((e, u) => e)).ToList<ScheduleTask>().ForEach((Action<ScheduleTask>) (x => this._scheduleTaskService.DeleteTask(x)));
    }
  }
}
