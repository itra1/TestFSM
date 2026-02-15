namespace Assets.Scripts.App.Base
{
	public struct GlobalModelKeyNames
	{
		public const string StartButtonInteractable = "StartButtonInteractable";
		public const string StopButtonInteractable = "StopButtonInteractable";
		public const string CarouselActive = "CarouselActive";
		public const string CarouselState = "CarouselState";
		public const string Event = "Event";

		public static string GetSubscribeName(string name) => $"On{name}Changed";
	}
}
