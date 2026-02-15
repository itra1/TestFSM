using Assets.Scripts.Ui.Controllers;
using Assets.Scripts.Ui.Controllers.Factorys;
using Assets.Scripts.Ui.Presenters;
using Assets.Scripts.Ui.Presenters.Factorys;
using NUnit.Framework;

namespace Assets.Tests
{
	public class TestFactorys
	{
		[Test]
		public void TestWindowPresenterFactory()
		{
			var factory = new WindowPresenterFactory();

			var instance = factory.GetInstance(typeof(MainWindowPresenter), null);
			Assert.IsNotNull(instance);
		}

		[Test]
		public void TestWindowControllerrFactory()
		{
			var factory = new WindowControllerFactory();

			var instance = factory.Get<MainWindowController>();
			Assert.IsNotNull(instance, "No create instance MainWindowController");
		}

		//[UnityTest]
		//public IEnumerator NewTestScriptWithEnumeratorPasses()
		//{
		//	yield return null;
		//}
	}
}