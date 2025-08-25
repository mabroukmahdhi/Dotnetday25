// ---------------------------------------------------------------
// Copyright (c) Mabrouk Mahdhi. All rights reserved.
// Made with love for .NET Day Switzerland 2025.
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Threading.Tasks;
using DotnetDay.Models.Foundations.Speakers;
using DotnetDay.Models.Foundations.Speakers.Exceptions;
using EFxceptions.Models.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Xeptions;

namespace DotnetDay.Services.Foundations.Speakers
{
    public partial class SpeakerService
    {
        private delegate ValueTask<Speaker> ReturningSpeakerFunction();
        private delegate IQueryable<Speaker> ReturningSpeakersFunction();

        private async ValueTask<Speaker> TryCatch(ReturningSpeakerFunction returningSpeakerFunction)
        {
            try
            {
                return await returningSpeakerFunction();
            }
            catch (NullSpeakerException nullSpeakerException)
            {
                throw CreateAndLogValidationException(nullSpeakerException);
            }
            catch (InvalidSpeakerException invalidSpeakerException)
            {
                throw CreateAndLogValidationException(invalidSpeakerException);
            }
            catch (SqlException sqlException)
            {
                var failedSpeakerStorageException =
                    new FailedSpeakerStorageException(sqlException);

                throw CreateAndLogCriticalDependencyException(failedSpeakerStorageException);
            }
            catch (NotFoundSpeakerException notFoundSpeakerException)
            {
                throw CreateAndLogValidationException(notFoundSpeakerException);
            }
            catch (DuplicateKeyException duplicateKeyException)
            {
                var alreadyExistsSpeakerException =
                    new AlreadyExistsSpeakerException(duplicateKeyException);

                throw CreateAndLogDependencyValidationException(alreadyExistsSpeakerException);
            }
            catch (ForeignKeyConstraintConflictException foreignKeyConstraintConflictException)
            {
                var invalidSpeakerReferenceException =
                    new InvalidSpeakerReferenceException(foreignKeyConstraintConflictException);

                throw CreateAndLogDependencyValidationException(invalidSpeakerReferenceException);
            }
            catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
            {
                var lockedSpeakerException = new LockedSpeakerException(dbUpdateConcurrencyException);

                throw CreateAndLogDependencyValidationException(lockedSpeakerException);
            }
            catch (DbUpdateException databaseUpdateException)
            {
                var failedSpeakerStorageException =
                    new FailedSpeakerStorageException(databaseUpdateException);

                throw CreateAndLogDependencyException(failedSpeakerStorageException);
            }
            catch (Exception exception)
            {
                var failedSpeakerServiceException =
                    new FailedSpeakerServiceException(exception);

                throw CreateAndLogServiceException(failedSpeakerServiceException);
            }
        }

        private IQueryable<Speaker> TryCatch(ReturningSpeakersFunction returningSpeakersFunction)
        {
            try
            {
                return returningSpeakersFunction();
            }
            catch (SqlException sqlException)
            {
                var failedSpeakerStorageException =
                    new FailedSpeakerStorageException(sqlException);
                throw CreateAndLogCriticalDependencyException(failedSpeakerStorageException);
            }
            catch (Exception exception)
            {
                var failedSpeakerServiceException =
                    new FailedSpeakerServiceException(exception);

                throw CreateAndLogServiceException(failedSpeakerServiceException);
            }
        }

        private SpeakerValidationException CreateAndLogValidationException(Xeption exception)
        {
            var speakerValidationException =
                new SpeakerValidationException(exception);

            this.loggingBroker.LogError(speakerValidationException);

            return speakerValidationException;
        }

        private SpeakerDependencyException CreateAndLogCriticalDependencyException(Xeption exception)
        {
            var speakerDependencyException = new SpeakerDependencyException(exception);
            this.loggingBroker.LogCritical(speakerDependencyException);

            return speakerDependencyException;
        }

        private SpeakerDependencyValidationException CreateAndLogDependencyValidationException(Xeption exception)
        {
            var speakerDependencyValidationException =
                new SpeakerDependencyValidationException(exception);

            this.loggingBroker.LogError(speakerDependencyValidationException);

            return speakerDependencyValidationException;
        }

        private SpeakerDependencyException CreateAndLogDependencyException(
            Xeption exception)
        {
            var speakerDependencyException = new SpeakerDependencyException(exception);
            this.loggingBroker.LogError(speakerDependencyException);

            return speakerDependencyException;
        }

        private SpeakerServiceException CreateAndLogServiceException(
            Xeption exception)
        {
            var speakerServiceException = new SpeakerServiceException(exception);
            this.loggingBroker.LogError(speakerServiceException);

            return speakerServiceException;
        }
    }
}