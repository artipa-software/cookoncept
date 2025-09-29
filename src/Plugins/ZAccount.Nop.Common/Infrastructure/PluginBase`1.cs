// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Infrastructure.PluginBase`1
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Core;
using Nop.Core.Domain.Cms;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Localization;
using Nop.Core.Infrastructure;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Plugins;
using Nop.Web.Framework.Menu;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using ZAccount.Nop.Common.Configuration;
using ZAccount.Nop.Common.Extensions;
using ZAccount.Nop.Common.Logging;
using ZAccount.Nop.Common.ScheduleTasks;

#nullable disable
namespace ZAccount.Nop.Common.Infrastructure
{
  public abstract class PluginBase<TPluginSettings> : BasePlugin where TPluginSettings : IPluginSettings, new()
  {
    private readonly ISettingService _settingService;
    private readonly ILogger _logger;
    private readonly ILanguageService _languageService;
    private readonly ILocalizationService _localizationService;
    private readonly INopFileProvider _nopFileProvider;
    private readonly IWebHelper _webHelper;
    private readonly IScheduleTaskManager _scheduleTaskManager;
    private readonly Lazy<string> _lazySystemName;

    protected PluginBase(
      ISettingService settingService,
      ILogger logger,
      ILanguageService languageService,
      ILocalizationService localizationService,
      IPluginService pluginService,
      INopFileProvider nopFileProvider,
      IWebHelper webHelper,
      IScheduleTaskManager scheduleTaskManager)
    {
      PluginBase<TPluginSettings> pluginBase = this;
      this._settingService = settingService;
      this._logger = logger;
      this._languageService = languageService;
      this._localizationService = localizationService;
      this._nopFileProvider = nopFileProvider;
      this._webHelper = webHelper;
      this._scheduleTaskManager = scheduleTaskManager;
      this._lazySystemName = new Lazy<string>((Func<string>) (() => ((PluginDescriptorBaseInfo) pluginService.GetPluginDescriptors<IPlugin>((LoadPluginsMode) 0, (Customer) null, 0, (string) null, "", (string) null, (string) null).First<PluginDescriptor>((Func<PluginDescriptor, bool>) (desc => desc.PluginType == ((object) pluginBase).GetType()))).SystemName));
    }

    protected abstract string LanguagesDirPath { get; }

    protected string StoreLocation => this._webHelper.GetStoreLocation(new bool?());

    public virtual void Install()
    {
      this._logger.LogInfo("Installing plugin");
      this.InitSettings();
      this.InitLocalization();
      this.EnableWidget();
      this.InstallScheduledTasks();
      this.InstallOtherStuff();
      base.Install();
      this._logger.LogInfo("Installation finished");
    }

    protected virtual void InitSettings()
    {
      TPluginSettings defaultSettings = this.GetDefaultSettings();
      TPluginSettings currentSettings = this._settingService.LoadSetting<TPluginSettings>(0);
      if (this._settingService.SettingExists<TPluginSettings, bool>(currentSettings, (Expression<Func<TPluginSettings, bool>>) (set => set.RemoveSettingsOnPlugingUninstall), 0) && !currentSettings.RemoveSettingsOnPlugingUninstall)
      {
        this.SetDefaultsForMissingValues(currentSettings, defaultSettings);
        this._settingService.SaveSetting<TPluginSettings>(currentSettings, 0);
      }
      else
        this._settingService.SaveSetting<TPluginSettings>(defaultSettings, 0);
    }

    protected virtual void EnableWidget()
    {
      if (!((IEnumerable<Type>) ((object) this).GetType().GetInterfaces()).Contains<Type>(typeof (IWidgetPlugin)))
        return;
      WidgetSettings widgetSettings = this._settingService.LoadSetting<WidgetSettings>(0);
      widgetSettings.ActiveWidgetSystemNames.Add(this.GetSystemName());
      widgetSettings.ActiveWidgetSystemNames = widgetSettings.ActiveWidgetSystemNames.Distinct<string>().ToList<string>();
      this._settingService.SaveSetting<WidgetSettings>(widgetSettings, 0);
    }

    protected virtual void DisableWidget()
    {
      WidgetSettings widgetSettings = this._settingService.LoadSetting<WidgetSettings>(0);
      widgetSettings.ActiveWidgetSystemNames.RemoveAll((Predicate<string>) (x => x == this.GetSystemName()));
      this._settingService.SaveSetting<WidgetSettings>(widgetSettings, 0);
    }

    protected virtual void SetDefaultsForMissingValues(
      TPluginSettings currentSettings,
      TPluginSettings defaultSettings)
    {
      this.SetDefaultValueWhenSettingNotExists<bool>((Expression<Func<TPluginSettings, bool>>) (set => set.RemoveLocalizationOnPluginUninstall), currentSettings, defaultSettings);
      this.SetDefaultValueWhenSettingNotExists<bool>((Expression<Func<TPluginSettings, bool>>) (set => set.RemoveSettingsOnPlugingUninstall), currentSettings, defaultSettings);
    }

    protected void SetDefaultValueWhenSettingNotExists<TValue>(
      Expression<Func<TPluginSettings, TValue>> propertySelector,
      TPluginSettings settings,
      TPluginSettings defaultSettings)
    {
      if (this._settingService.SettingExists<TPluginSettings, TValue>(settings, propertySelector, 0))
        return;
      TValue obj = propertySelector.Compile()(defaultSettings);
      propertySelector.BuildSetPropertyValueAction<TPluginSettings, TValue>()(settings, obj);
    }

    protected virtual TPluginSettings GetDefaultSettings()
    {
      return new TPluginSettings()
      {
        RemoveSettingsOnPlugingUninstall = true,
        RemoveLocalizationOnPluginUninstall = true
      };
    }

    protected virtual void InitLocalization()
    {
      DirectoryInfo directoryInfo = new DirectoryInfo(this._nopFileProvider.MapPath(this.LanguagesDirPath));
      if (!directoryInfo.Exists)
        return;
      IList<Language> allLanguages = this._languageService.GetAllLanguages(true, 0);
      FileInfo defaultLocalization = this.GetDefaultLocalizationFile();
      if (defaultLocalization == null)
        return;
      allLanguages.ToList<Language>().ForEach((Action<Language>) (lang =>
      {
        using (StreamReader streamReader = new StreamReader(defaultLocalization.FullName))
          this._localizationService.ImportResourcesFromXml(lang, streamReader, true);
      }));
      Regex regexLangCulture = new Regex("(^[^\\.]*\\.)?(?<langCode>[a-z]{2,3}-[a-z]{2,3}(-[a-z]{2,3})?)\\.xml", RegexOptions.IgnoreCase | RegexOptions.Compiled);
      ((IEnumerable<FileInfo>) directoryInfo.GetFiles("*.xml", SearchOption.TopDirectoryOnly)).Where<FileInfo>((Func<FileInfo, bool>) (file => regexLangCulture.IsMatch(file.Name))).Select(file => new
      {
        FileInfo = file,
        LanguageCulture = regexLangCulture.Match(file.Name).Groups["langCode"].Value
      }).Join((IEnumerable<Language>) allLanguages, local => local.LanguageCulture.ToLower(), (Func<Language, string>) (lang => lang.LanguageCulture.ToLower()), (local, lang) => new
      {
        FileInfo = local.FileInfo,
        Language = lang
      }).ToList().ForEach(item =>
      {
        using (StreamReader streamReader = new StreamReader(item.FileInfo.FullName))
          this._localizationService.ImportResourcesFromXml(item.Language, streamReader, true);
      });
    }

    private FileInfo GetDefaultLocalizationFile()
    {
      DirectoryInfo directoryInfo = new DirectoryInfo(this._nopFileProvider.MapPath(this.LanguagesDirPath));
      return !directoryInfo.Exists ? (FileInfo) null : ((IEnumerable<FileInfo>) directoryInfo.GetFiles("*.xml", SearchOption.TopDirectoryOnly)).OrderBy<FileInfo, string>((Func<FileInfo, string>) (file => file.Name)).FirstOrDefault<FileInfo>();
    }

    protected virtual List<string> GetAllResourceNames()
    {
      FileInfo localizationFile = this.GetDefaultLocalizationFile();
      return localizationFile == null ? Enumerable.Empty<string>().ToList<string>() : XDocument.Load(localizationFile.FullName).Root.XPathSelectElements("//Language/LocaleResource").Select<XElement, string>((Func<XElement, string>) (el => el.Attribute((XName) "Name").Value)).ToList<string>();
    }

    public virtual void Uninstall()
    {
      this._logger.LogInfo("Uninstalling plugin");
      this.RemoveLocalization();
      this.RemoveSettings();
      this.DisableWidget();
      this.UninstallScheduledTasks();
      this.UninstallOtherStuff();
      base.Uninstall();
      this._logger.LogInfo("Uninstallation finished");
    }

    protected virtual void InstallScheduledTasks()
    {
      this._scheduleTaskManager.RegisterPluginScheduleTasks(this._lazySystemName.Value);
    }

    protected virtual void UninstallScheduledTasks()
    {
      this._scheduleTaskManager.UnregisterPluginScheduleTasks(this._lazySystemName.Value);
    }

    protected virtual void InstallOtherStuff()
    {
    }

    protected virtual void UninstallOtherStuff()
    {
    }

    protected virtual void RemoveLocalization()
    {
      if (!this._settingService.LoadSetting<TPluginSettings>(0).RemoveLocalizationOnPluginUninstall)
        return;
      this.GetAllResourceNames().Distinct<string>().ToList<string>().ForEach((Action<string>) (resourceName => this._localizationService.DeletePluginLocaleResource(resourceName)));
    }

    protected virtual void RemoveSettings()
    {
      if (!this._settingService.LoadSetting<TPluginSettings>(0).RemoveSettingsOnPlugingUninstall)
        return;
      this._settingService.DeleteSetting<TPluginSettings>();
    }

    public virtual void ManageSiteMap(SiteMapNode rootNode)
    {
      SiteMapNode siteMapNode1 = rootNode.ChildNodes.FirstOrDefault<SiteMapNode>((Func<SiteMapNode, bool>) (node => node.SystemName == "Third party plugins")) ?? rootNode;
      string companyNodeSystemName = this.CreateCompanySiteMapNode().SystemName;
      SiteMapNode siteMapNode2 = siteMapNode1.ChildNodes.FirstOrDefault<SiteMapNode>((Func<SiteMapNode, bool>) (node => node.SystemName == companyNodeSystemName));
      if (siteMapNode2 == null)
        siteMapNode1.ChildNodes.Add(siteMapNode2 = this.CreateCompanySiteMapNode());
      SiteMapNode pluginNode = this.CreatePluginSiteMapNode();
      siteMapNode2.ChildNodes.Add(pluginNode);
      this.CreatePluginActionSiteMapNodes().ToList<SiteMapNode>().ForEach((Action<SiteMapNode>) (node => pluginNode.ChildNodes.Add(node)));
    }

    protected virtual SiteMapNode CreateCompanySiteMapNode()
    {
      return new SiteMapNode()
      {
        SystemName = "ZAccount.Company",
        Title = "zaccount.cz",
        Visible = true,
        IconClass = "fa-hand-o-right"
      };
    }

    protected virtual SiteMapNode CreatePluginSiteMapNode()
    {
      return new SiteMapNode()
      {
        SystemName = this.GetSystemName(),
        Title = ((object) this).GetType().Name,
        Visible = true,
        IconClass = "fa-puzzle-piece"
      };
    }

    protected virtual IEnumerable<SiteMapNode> CreatePluginActionSiteMapNodes()
    {
      return (IEnumerable<SiteMapNode>) new SiteMapNode[1]
      {
        new SiteMapNode()
        {
          SystemName = this.GetSystemName() + ".Configure",
          Title = this._localizationService.GetResource("Admin.Configuration.Plugins.Fields.Configure"),
          Url = this.GetConfigurationPageUrl(),
          Visible = true,
          IconClass = "fa-cog"
        }
      };
    }

    protected string GetSystemName() => this._lazySystemName.Value;

    public virtual void Update(string currentVersion, string targetVersion)
    {
      Version result1;
      Version result2;
      if (Version.TryParse(currentVersion, out result1) && Version.TryParse(targetVersion, out result2))
        this.Update(result1, result2);
      this._logger.LogInfo("Updated plugin version from " + currentVersion + " to " + targetVersion);
    }

    public virtual void Update(Version installedVersion, Version targetVersion)
    {
    }

    protected class LocalizationItem
    {
      public string ResourceName { get; set; }

      public string ResourceValue { get; set; }

      public string LanguageCulture { get; set; }
    }
  }
}
