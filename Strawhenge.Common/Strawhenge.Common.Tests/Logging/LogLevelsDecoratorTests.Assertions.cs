using Xunit;

namespace Strawhenge.Common.Tests.Logging
{
    public partial class LogLevelsDecoratorTests
    {
        void VerifyInformationLogged() => Assert.Contains(Info, _innerLogger.Information);

        void VerifyInformationNotLogged() => Assert.DoesNotContain(Info, _innerLogger.Information);

        void VerifyWarningLogged() => Assert.Contains(Warning, _innerLogger.Warnings);

        void VerifyWarningNotLogged() => Assert.DoesNotContain(Warning, _innerLogger.Warnings);

        void VerifyErrorLogged() => Assert.Contains(Error, _innerLogger.Errors);

        void VerifyErrorNotLogged() => Assert.DoesNotContain(Error, _innerLogger.Errors);

        void VerifyExceptionLogged() => Assert.Contains(Exception, _innerLogger.Exceptions);

        void VerifyExceptionNotLogged() => Assert.DoesNotContain(Exception, _innerLogger.Exceptions);
    }
}