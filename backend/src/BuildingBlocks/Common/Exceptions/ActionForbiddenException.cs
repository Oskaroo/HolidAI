namespace HolidAI.BuildingBlocks.Common.Exceptions;

public class ActionForbiddenException : Exception
{
    public string ErrorCode { get; }

    public ActionForbiddenException(string errorCode) => ErrorCode = errorCode;
}