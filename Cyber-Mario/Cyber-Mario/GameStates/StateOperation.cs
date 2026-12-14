namespace CyberMario.GameStates;
public enum StateOperation
{
    Push,       // Add on top
    Pop,        // Remove top
    Replace,    // Remove top and add on top
    Change,     // Clear all, push this
    Remove      // Remove this specific one (if exists)
}