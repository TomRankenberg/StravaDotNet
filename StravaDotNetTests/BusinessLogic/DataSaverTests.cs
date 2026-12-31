using Contracts.Interfaces;
using Data.BusinessLogic;
using Data.Models.Strava;
using NSubstitute;
using Xunit;

namespace StravaDotNetTests.BusinessLogic
{
    public class DataSaverTests
    {
        [Fact]
        public async Task SaveStreams_DoesNotSaveStreamSetWhenAllStreamsAreNull()
        {
            var unitOfWork = Substitute.For<IUnitOfWork>();
            var streamSetRepository = Substitute.For<IStreamSetRepo>();
            unitOfWork.StreamSets.Returns(streamSetRepository);
            var dataSaver = new DataSaver(unitOfWork);

            await dataSaver.SaveStreams(new StreamSet(), 1);

            await streamSetRepository.DidNotReceive().AddStreamSetAsync(Arg.Any<IStreamSet>());
        }

        [Fact]
        public async Task SaveStreams_ThrowsAndDoesNotSaveStreamsWhenStreamSetIdWasNotGenerated()
        {
            var unitOfWork = Substitute.For<IUnitOfWork>();
            var streamSetRepository = Substitute.For<IStreamSetRepo>();
            unitOfWork.StreamSets.Returns(streamSetRepository);
            var dataSaver = new DataSaver(unitOfWork);
            var streamSet = new StreamSet { Altitude = new AltitudeStream() };

            await Xunit.Assert.ThrowsAsync<InvalidOperationException>(() => dataSaver.SaveStreams(streamSet, 1));

            await unitOfWork.AltitudeStreams.DidNotReceive().AddAltitudeStreamAsync(Arg.Any<IAltitudeStream>());
        }
    }
}
