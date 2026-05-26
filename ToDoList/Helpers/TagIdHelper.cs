namespace ToDoList.Helpers;

public static class TagIdHelper
{
    public static bool TryGetId(object? tag, out long id)
    {
        switch (tag)
        {
            case long l:
                id = l;
                return true;
            case int i:
                id = i;
                return true;
            default:
                id = 0;
                return false;
        }
    }
}
