using System.Windows.Input;

namespace Task_01
{
    internal class MyCommands
    {
        public static RoutedUICommand Exit{get;set;}
        static MyCommands()
        {
            InputGestureCollection inputGestureCollection = new InputGestureCollection();
            inputGestureCollection.Add(new KeyGesture(Key.T,ModifierKeys.Control, "Ctrl+T"));
            Exit = new RoutedUICommand("Exit", "Exit", typeof(MyCommands), inputGestureCollection);
        }
    }
}