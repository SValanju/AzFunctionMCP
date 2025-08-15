namespace AzFunctionMCP;

public static class ToolDefinitions
{
    public static class HelloWorldTool
    {
        public const string Name = "HelloWorldTool";
        public const string Description = "A simple tool that says: Hello World!";
    }


    public static class ReverseMessageTool
    {
        public const string Name = "ReverseMessageTool";
        public const string Description = "Echoes back message in reverse.";

        public static class Param
        {
            public const string Name = "Message";
            public const string Description = "The Message to reverse";
        }
    }

    public static class MultiplyNumbersTool
    {
        public const string Name = "MultiplyNumbersTool";
        public const string Description = "A tool that shows paramater usage by asking for two numbers and multiplying them together";

        public static class Param1
        {
            public const string Name = "FirstNumber";
            public const string Description = "The first number to multiply";
        }

        public static class Param2
        {
            public const string Name = "SecondNumber";
            public const string Description = "The second number to multiply";
        }
    }

    public static class DataTypes
    {
        public const string Number = "number";
        public const string String = "string";
    }
}