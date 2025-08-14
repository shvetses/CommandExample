using System.Windows.Input;

namespace Task_01
{
    internal class MyCommands
    {
        public static RoutedUICommand ExitCommand{get;set;}

        static MyCommands()
        {
            InputGestureCollection inputGestureCollection = new InputGestureCollection();
            inputGestureCollection.Add(new KeyGesture(Key.T,ModifierKeys.Control, "Ctrl+T"));
            ExitCommand = new RoutedUICommand("Выход", "Exit", typeof(MyCommands), inputGestureCollection);
        }
    }
}
