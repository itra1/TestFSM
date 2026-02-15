using Assets.Scripts.Ui;
using Assets.Scripts.Ui.Controllers;
using NUnit.Framework;

namespace Assets.Tests
{
	public class TestProviders
	{
		[Test]
		public void TestUiProvider()
		{
			_ = new UiProvider();
			var instance = UiProvider.GetController<MainWindowController>();
			Assert.IsNotNull(instance);
		}
	}
}
