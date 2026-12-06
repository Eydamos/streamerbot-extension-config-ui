using System;
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Tests.Storage.Host;
using NUnit.Framework;
using Streamer.bot.Plugin.Interface;

namespace ExtensionConfigUi.Tests.Api;

[TestFixture]
public class ConfigUiTests
{
    [Test]
    public void Show_WithoutDefinition_Throws()
    {
        (IInlineInvokeProxy cph, _) = CphProxy.Create((_, _) => null);

        Assert.Throws<ArgumentNullException>(() => ConfigUi.Show(null!, cph));
    }

    [Test]
    public void Show_WithoutCph_Throws()
    {
        ConfigDefinition definition = ConfigBuilder
            .Create("anna", "demo")
            .Text("greeting", field => field.Label("Greeting"))
            .Build();

        Assert.Throws<ArgumentNullException>(() => ConfigUi.Show(definition, null!));
    }
}
