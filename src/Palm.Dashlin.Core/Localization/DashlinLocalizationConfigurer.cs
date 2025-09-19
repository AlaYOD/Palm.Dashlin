using Abp.Configuration.Startup;
using Abp.Localization.Dictionaries;
using Abp.Localization.Dictionaries.Xml;
using Abp.Reflection.Extensions;

namespace Palm.Dashlin.Localization;

public static class DashlinLocalizationConfigurer
{
    public static void Configure(ILocalizationConfiguration localizationConfiguration)
    {
        localizationConfiguration.Sources.Add(
            new DictionaryBasedLocalizationSource(DashlinConsts.LocalizationSourceName,
                new XmlEmbeddedFileLocalizationDictionaryProvider(
                    typeof(DashlinLocalizationConfigurer).GetAssembly(),
                    "Palm.Dashlin.Localization.SourceFiles"
                )
            )
        );
    }
}
