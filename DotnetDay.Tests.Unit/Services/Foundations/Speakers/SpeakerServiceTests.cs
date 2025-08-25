// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using DotnetDay.Brokers.DateTimes;
using DotnetDay.Brokers.Loggings;
using DotnetDay.Brokers.Storages;
using DotnetDay.Models.Foundations.Speakers;
using DotnetDay.Services.Foundations.Speakers;
using Microsoft.Data.SqlClient;
using Moq;
using Tynamix.ObjectFiller;
using Xeptions;

namespace DotnetDay.Tests.Unit.Services.Foundations.Speakers
{
    public partial class SpeakerServiceTests
    {
        private readonly Mock<IStorageBroker> storageBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly SpeakerService speakerService;

        public SpeakerServiceTests()
        {
            this.storageBrokerMock = new Mock<IStorageBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.speakerService = new SpeakerService(
                storageBroker: this.storageBrokerMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<int> MinutesBeforeOrAfter()
        {
            int randomNumber = GetRandomNumber();
            int randomNegativeNumber = GetRandomNegativeNumber();

            return new TheoryData<int>
            {
                randomNumber,
                randomNegativeNumber
            };
        }

        private static SqlException CreateSqlException() =>
            (SqlException)RuntimeHelpers.GetUninitializedObject(typeof(SqlException));

        private static string GetRandomString() =>
            new MnemonicString(wordCount: GetRandomNumber()).GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static int GetRandomNegativeNumber() =>
            -1 * new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Exception expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static Speaker CreateRandomSpeaker(DateTimeOffset dates) =>
            CreateSpeakerFiller(dates).Create();

        private static Speaker CreateRandomSpeaker() =>
            CreateSpeakerFiller(dates: GetRandomDateTimeOffset()).Create();

        private static IQueryable<Speaker> CreateRandomSpeakers()
        {
            return CreateSpeakerFiller(GetRandomDateTimeOffset())
                .Create(count: GetRandomNumber())
                    .AsQueryable();
        }

        private static Speaker CreateRandomModifySpeaker(DateTimeOffset dates)
        {
            int randomDaysInPast = GetRandomNumber();
            Speaker randomSpeaker = CreateRandomSpeaker(dates);

            randomSpeaker.CreatedDate =
                randomSpeaker.CreatedDate.AddDays(randomDaysInPast);

            return randomSpeaker;
        }

        private static Filler<Speaker> CreateSpeakerFiller(DateTimeOffset dates)
        {
            var filler = new Filler<Speaker>();

            filler.Setup()
                .OnType<DateTimeOffset>().Use(dates);

            return filler;
        }
    }
}