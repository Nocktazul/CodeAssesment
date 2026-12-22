using CodeAssessment.Database.Utils;

namespace CodeAssessment.Lib.Utils
{
    internal class Operations
    {
        internal static async Task<OperationResult> ExecuteAsync(
            Func<Task<OperationResult>> action, 
            string? failMessage = null)
        {
            try
            {
                return await action();
            }
            catch (Exception ex)
            {
                return OperationResult.GetFailure(failMessage ?? ex.Message);
            }
        }
    }
}
