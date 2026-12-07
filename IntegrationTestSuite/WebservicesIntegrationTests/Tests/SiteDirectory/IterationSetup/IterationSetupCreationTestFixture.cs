// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IterationSetupCreationTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2016-2026 Starion Group S.A.
//
//   Licensed under the Apache License, Version 2.0 (the "License");
//   you may not use this file except in compliance with the License.
//   You may obtain a copy of the License at
//
//      http://www.apache.org/licenses/LICENSE-2.0
//
//   Unless required by applicable law or agreed to in writing, software
//   distributed under the License is distributed on an "AS IS" BASIS,
//   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//   See the License for the specific language governing permissions and
//   limitations under the License.
//
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace WebservicesIntegrationTests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using NUnit.Framework;

    using WebservicesIntegrationTests.Net;

    /// <summary>
    /// Integration tests for the creation of an IterationSetup (and its Iteration) from a source IterationSetup, in
    /// particular from a source that is not the last iteration of the model. A new iteration must be equivalent to its
    /// source iteration as it was when it was frozen, without duplicate things, and must not change the existing
    /// iterations. See STARIONGROUP/COMET-IME-Community-Edition#1518.
    /// </summary>
    [TestFixture]
    public class IterationSetupCreationTestFixture : WebClientTestFixtureBaseWithDatabaseRestore
    {
        /// <summary>
        /// The iid of the SiteDirectory of the seed
        /// </summary>
        private static readonly Guid SiteDirectoryIid = Guid.Parse("f13de6f8-b03a-46e7-a492-53b2f260f294");

        /// <summary>
        /// The iid of the SiteReferenceDataLibrary of the seed
        /// </summary>
        private static readonly Guid SiteReferenceDataLibraryIid = Guid.Parse("c454c687-ba3e-44c4-86bc-44544b2c7880");

        /// <summary>
        /// The iid of the EngineeringModelSetup of the seed
        /// </summary>
        private static readonly Guid EngineeringModelSetupIid = Guid.Parse("116f6253-89bb-47d4-aa24-d11d197e43c9");

        /// <summary>
        /// The iid of the EngineeringModel of the seed
        /// </summary>
        private static readonly Guid EngineeringModelIid = Guid.Parse("9ec982e4-ef72-4953-aa85-b158a95d8d56");

        /// <summary>
        /// The iid of the first IterationSetup of the seed
        /// </summary>
        private static readonly Guid FirstIterationSetupIid = Guid.Parse("86163b0e-8341-4316-94fc-93ed60ad0dcf");

        /// <summary>
        /// The iid of the first Iteration of the seed
        /// </summary>
        private static readonly Guid FirstIterationIid = Guid.Parse("e163c5ad-f32b-4387-b805-f4b34600bc2c");

        /// <summary>
        /// The iid of the "TST" DomainOfExpertise of the seed
        /// </summary>
        private static readonly Guid TestDomainIid = Guid.Parse("0e92edde-fdff-41db-9b1d-f2e484f12535");

        /// <summary>
        /// The iid of the additional DomainOfExpertise of the seed
        /// </summary>
        private static readonly Guid AdditionalDomainIid = Guid.Parse("eb759723-14b9-49f4-8611-544d037bb764");

        /// <summary>
        /// The iid of the PersonRole of the seed
        /// </summary>
        private static readonly Guid PersonRoleIid = Guid.Parse("2428f4d9-f26d-4112-9d56-1c940748df69");

        /// <summary>
        /// The iid of the ParticipantRole of the seed
        /// </summary>
        private static readonly Guid ParticipantRoleIid = Guid.Parse("ee3ae5ff-ac5e-4957-bab1-7698fba2a267");

        /// <summary>
        /// The iid of the "Test Element Definition" of the seed
        /// </summary>
        private static readonly Guid TestElementDefinitionIid = Guid.Parse("f73860b2-12f0-43e4-b8b2-c81862c0a159");

        /// <summary>
        /// The iid of the "Test 2 Element Definition" of the seed
        /// </summary>
        private static readonly Guid TestTwoElementDefinitionIid = Guid.Parse("fe9295c5-af99-494e-86ff-e715837806ae");

        /// <summary>
        /// The iid of the first ElementUsage of the seed
        /// </summary>
        private static readonly Guid TestElementUsageIid = Guid.Parse("75399754-ee45-4bca-b033-63e2019870d1");

        /// <summary>
        /// The iid of the second ElementUsage of the seed
        /// </summary>
        private static readonly Guid TestElementUsageTwoIid = Guid.Parse("f95a1580-e533-4185-b520-208615780afe");

        [Test]
        [Category("POST")]
        public void VerifyThatAnIterationCanBeCreatedFromTheLastIteration()
        {
            var firstIteration = this.GetIteration(EngineeringModelIid, FirstIterationIid);

            var second = this.CreateIterationSetup(EngineeringModelSetupIid, FirstIterationSetupIid);

            Assert.That(second.IterationNumber, Is.EqualTo(2));

            AssertEquivalent(this.GetIteration(EngineeringModelIid, second.IterationIid), firstIteration);
        }

        [Test]
        [Category("POST")]
        public void VerifyThatAnIterationCanBeCreatedFromAnOlderIteration()
        {
            var firstIteration = this.GetIteration(EngineeringModelIid, FirstIterationIid);

            this.CreateIterationSetup(EngineeringModelSetupIid, FirstIterationSetupIid);
            var third = this.CreateIterationSetup(EngineeringModelSetupIid, FirstIterationSetupIid);

            Assert.That(third.IterationNumber, Is.EqualTo(3));

            AssertEquivalent(this.GetIteration(EngineeringModelIid, third.IterationIid), firstIteration);
        }

        [Test]
        [Category("POST")]
        public void VerifyThatAnIterationCanBeCreatedFromAnOlderIterationThatContainsThingsCreatedByAnotherUser()
        {
            var (jane, _) = this.CreateParticipant("jane", "jane");

            // a thing created by another person than the one who creates the iteration used to be read once per
            // actor, which made the save of its revision fail with a duplicate key on <Thing>_REV_PK
            var elementDefinitionIid = Guid.NewGuid();
            var elementUsageIid = Guid.NewGuid();

            this.Post(jane, IterationUri(EngineeringModelIid, FirstIterationIid), PostBody(
                create:
                [
                    ElementDefinition(elementDefinitionIid, "JaneElementDefinition", AdditionalDomainIid, elementUsageIid),
                    ElementUsage(elementUsageIid, "JaneElementUsage", AdditionalDomainIid, TestElementDefinitionIid)
                ],
                update: [IterationElementUpdate(FirstIterationIid, elementDefinitionIid)]));

            var firstIteration = this.GetIteration(EngineeringModelIid, FirstIterationIid);

            this.CreateIterationSetup(EngineeringModelSetupIid, FirstIterationSetupIid);
            var third = this.CreateIterationSetup(EngineeringModelSetupIid, FirstIterationSetupIid);

            var thirdIteration = this.GetIteration(EngineeringModelIid, third.IterationIid);

            AssertEquivalent(thirdIteration, firstIteration);

            Assert.Multiple(() =>
            {
                Assert.That(thirdIteration.Contains(elementDefinitionIid), Is.True);
                Assert.That(thirdIteration.Contains(elementUsageIid), Is.True);
            });
        }

        [Test]
        [Category("POST")]
        public void VerifyThatCreatingAnIterationFromAnOlderIterationDoesNotChangeTheExistingIterations()
        {
            var second = this.CreateIterationSetup(EngineeringModelSetupIid, FirstIterationSetupIid);
            this.MakeChanges(second.IterationIid);

            var firstIterationBefore = this.WebClient.GetDto(IterationUri(EngineeringModelIid, FirstIterationIid, true));
            var secondIterationBefore = this.WebClient.GetDto(IterationUri(EngineeringModelIid, second.IterationIid, true));

            this.CreateIterationSetup(EngineeringModelSetupIid, FirstIterationSetupIid);

            var firstIterationAfter = this.WebClient.GetDto(IterationUri(EngineeringModelIid, FirstIterationIid, true));
            var secondIterationAfter = this.WebClient.GetDto(IterationUri(EngineeringModelIid, second.IterationIid, true));

            // the existing iterations are compared including their revision numbers
            Assert.Multiple(() =>
            {
                Assert.That(ToSortedJson(firstIterationAfter), Is.EqualTo(ToSortedJson(firstIterationBefore)), "the first iteration changed");
                Assert.That(ToSortedJson(secondIterationAfter), Is.EqualTo(ToSortedJson(secondIterationBefore)), "the second iteration changed");
            });
        }

        [Test]
        [Category("POST")]
        public void VerifyThatCreatingAnIterationFromAnOlderIterationDoesNotChangeTheExistingIterationsWhenAnotherUserChangedThem()
        {
            var (jane, _) = this.CreateParticipant("jane", "jane");

            var firstIteration = this.GetIteration(EngineeringModelIid, FirstIterationIid);
            var second = this.CreateIterationSetup(EngineeringModelSetupIid, FirstIterationSetupIid);

            // jane renames and deletes things created by the admin, and creates her own things in the second iteration
            var janeElementDefinitionIid = this.MakeChanges(second.IterationIid, jane);
            var janeElementUsageIid = Guid.NewGuid();

            this.Post(jane, IterationUri(EngineeringModelIid, second.IterationIid), PostBody(
                create: [ElementUsage(janeElementUsageIid, "JaneElementUsage", AdditionalDomainIid, TestElementDefinitionIid)],
                update:
                [
                    new JObject
                    {
                        [PropertyNames.ClassKind] = "ElementDefinition",
                        [PropertyNames.Iid] = janeElementDefinitionIid.ToString(),
                        ["containedElement"] = new JArray(janeElementUsageIid.ToString())
                    }
                ]));

            // the existing iterations are compared including their revision numbers
            var firstIterationBefore = this.WebClient.GetDto(IterationUri(EngineeringModelIid, FirstIterationIid, true));
            var secondIterationBefore = this.WebClient.GetDto(IterationUri(EngineeringModelIid, second.IterationIid, true));

            var third = this.CreateIterationSetup(EngineeringModelSetupIid, FirstIterationSetupIid);

            var firstIterationAfter = this.WebClient.GetDto(IterationUri(EngineeringModelIid, FirstIterationIid, true));
            var secondIterationAfter = this.WebClient.GetDto(IterationUri(EngineeringModelIid, second.IterationIid, true));
            var thirdIteration = this.GetIteration(EngineeringModelIid, third.IterationIid);
            var secondIteration = new IterationContent(secondIterationAfter);

            Assert.Multiple(() =>
            {
                Assert.That(ToSortedJson(firstIterationAfter), Is.EqualTo(ToSortedJson(firstIterationBefore)), "the first iteration changed");
                Assert.That(ToSortedJson(secondIterationAfter), Is.EqualTo(ToSortedJson(secondIterationBefore)), "the second iteration changed");

                // the changes of jane in the second iteration are kept in the second iteration only
                Assert.That(secondIteration.Contains(janeElementDefinitionIid), Is.True);
                Assert.That(secondIteration.Contains(janeElementUsageIid), Is.True);
                Assert.That(secondIteration.Contains(TestElementUsageTwoIid), Is.False);
                Assert.That(secondIteration.Get(TestTwoElementDefinitionIid)?[PropertyNames.Name]?.Value<string>(), Is.EqualTo("Renamed in a later iteration"));

                Assert.That(thirdIteration.Contains(janeElementDefinitionIid), Is.False);
                Assert.That(thirdIteration.Contains(janeElementUsageIid), Is.False);
            });

            AssertEquivalent(thirdIteration, firstIteration);
        }

        [Test]
        [Category("POST")]
        public void VerifyThatChangesOfALaterIterationAreNotCopiedToAnIterationCreatedFromAnOlderIteration()
        {
            var firstIteration = this.GetIteration(EngineeringModelIid, FirstIterationIid);

            var second = this.CreateIterationSetup(EngineeringModelSetupIid, FirstIterationSetupIid);
            var addedElementDefinitionIid = this.MakeChanges(second.IterationIid);

            var third = this.CreateIterationSetup(EngineeringModelSetupIid, FirstIterationSetupIid);

            var secondIteration = this.GetIteration(EngineeringModelIid, second.IterationIid);
            var thirdIteration = this.GetIteration(EngineeringModelIid, third.IterationIid);

            AssertEquivalent(thirdIteration, firstIteration);

            Assert.Multiple(() =>
            {
                Assert.That(thirdIteration.Contains(addedElementDefinitionIid), Is.False);
                Assert.That(thirdIteration.Get(TestTwoElementDefinitionIid)?[PropertyNames.Name]?.Value<string>(), Is.EqualTo("Test 2 Element Definition"));
                Assert.That(thirdIteration.Contains(TestElementUsageTwoIid), Is.True);

                Assert.That(secondIteration.Contains(addedElementDefinitionIid), Is.True);
                Assert.That(secondIteration.Get(TestTwoElementDefinitionIid)?[PropertyNames.Name]?.Value<string>(), Is.EqualTo("Renamed in a later iteration"));
                Assert.That(secondIteration.Contains(TestElementUsageTwoIid), Is.False);
            });
        }

        [Test]
        [Category("POST")]
        public void VerifyThatAnIterationCreatedFromAnOlderIterationContainsTheStateOfTheSourceIterationWhenItWasFrozen()
        {
            // create, update and delete things in the first iteration before it is frozen
            var addedElementDefinitionIid = this.MakeChanges(FirstIterationIid);

            var firstIteration = this.GetIteration(EngineeringModelIid, FirstIterationIid);

            this.CreateIterationSetup(EngineeringModelSetupIid, FirstIterationSetupIid);
            var third = this.CreateIterationSetup(EngineeringModelSetupIid, FirstIterationSetupIid);

            var thirdIteration = this.GetIteration(EngineeringModelIid, third.IterationIid);

            AssertEquivalent(thirdIteration, firstIteration);

            Assert.Multiple(() =>
            {
                Assert.That(thirdIteration.Contains(addedElementDefinitionIid), Is.True);
                Assert.That(thirdIteration.Get(TestTwoElementDefinitionIid)?[PropertyNames.Name]?.Value<string>(), Is.EqualTo("Renamed in a later iteration"));
                Assert.That(thirdIteration.Contains(TestElementUsageTwoIid), Is.False, "a deleted thing must not be restored");
            });
        }

        [Test]
        [Category("POST")]
        public void VerifyThatIterationsCanBeCreatedRepeatedlyFromOlderIterations()
        {
            var firstIteration = this.GetIteration(EngineeringModelIid, FirstIterationIid);

            var second = this.CreateIterationSetup(EngineeringModelSetupIid, FirstIterationSetupIid);
            var addedInSecondIid = this.MakeChanges(second.IterationIid);
            var secondIteration = this.GetIteration(EngineeringModelIid, second.IterationIid);

            var third = this.CreateIterationSetup(EngineeringModelSetupIid, FirstIterationSetupIid);
            var fourth = this.CreateIterationSetup(EngineeringModelSetupIid, FirstIterationSetupIid);
            var fifth = this.CreateIterationSetup(EngineeringModelSetupIid, second.IterationSetupIid);
            var sixth = this.CreateIterationSetup(EngineeringModelSetupIid, third.IterationSetupIid);

            Assert.That(new[] { third.IterationNumber, fourth.IterationNumber, fifth.IterationNumber, sixth.IterationNumber }, Is.EqualTo(new[] { 3, 4, 5, 6 }));

            AssertEquivalent(this.GetIteration(EngineeringModelIid, FirstIterationIid), firstIteration);
            AssertEquivalent(this.GetIteration(EngineeringModelIid, second.IterationIid), secondIteration);
            AssertEquivalent(this.GetIteration(EngineeringModelIid, third.IterationIid), firstIteration);
            AssertEquivalent(this.GetIteration(EngineeringModelIid, fourth.IterationIid), firstIteration);
            AssertEquivalent(this.GetIteration(EngineeringModelIid, sixth.IterationIid), firstIteration);

            var fifthIteration = this.GetIteration(EngineeringModelIid, fifth.IterationIid);
            AssertEquivalent(fifthIteration, secondIteration);
            Assert.That(fifthIteration.Contains(addedInSecondIid), Is.True);
        }

        [Test]
        [Category("POST")]
        public void VerifyThatAnIterationCanBeCreatedFromAnOlderIterationOfAnEmptyModel()
        {
            var (engineeringModelSetupIid, engineeringModelIid) = this.CreateEmptyEngineeringModel();

            var engineeringModelSetup = this.WebClient.GetDto(new Uri($"{this.Settings.Hostname}/SiteDirectory/{SiteDirectoryIid}/model/{engineeringModelSetupIid}")).Cast<JObject>().Single();
            var firstIterationSetupIid = Guid.Parse(engineeringModelSetup[PropertyNames.IterationSetup].Single().Value<string>());

            var firstIterationSetup = this.WebClient.GetDto(new Uri($"{this.Settings.Hostname}/SiteDirectory/{SiteDirectoryIid}/model/{engineeringModelSetupIid}/iterationSetup/{firstIterationSetupIid}")).Cast<JObject>().Single();
            var firstIterationIid = Guid.Parse(firstIterationSetup[PropertyNames.IterationIid].Value<string>());

            var firstIteration = this.GetIteration(engineeringModelIid, firstIterationIid);

            var second = this.CreateIterationSetup(engineeringModelSetupIid, firstIterationSetupIid);
            var third = this.CreateIterationSetup(engineeringModelSetupIid, firstIterationSetupIid);
            var fourth = this.CreateIterationSetup(engineeringModelSetupIid, second.IterationSetupIid);

            Assert.That(new[] { second.IterationNumber, third.IterationNumber, fourth.IterationNumber }, Is.EqualTo(new[] { 2, 3, 4 }));

            AssertEquivalent(this.GetIteration(engineeringModelIid, second.IterationIid), firstIteration);
            AssertEquivalent(this.GetIteration(engineeringModelIid, third.IterationIid), firstIteration);
            AssertEquivalent(this.GetIteration(engineeringModelIid, fourth.IterationIid), firstIteration);
        }

        [Test]
        [Category("POST")]
        public void VerifyThatAnIterationCanBeCreatedFromAnOlderIterationThatWasEmptied()
        {
            var second = this.CreateIterationSetup(EngineeringModelSetupIid, FirstIterationSetupIid);

            // delete all element definitions (and with them their contained element usages, parameters, ...)
            this.Post(this.WebClient, IterationUri(EngineeringModelIid, second.IterationIid), PostBody(
                delete:
                [
                    new JObject { [PropertyNames.ClassKind] = "ElementDefinition", [PropertyNames.Iid] = TestTwoElementDefinitionIid.ToString() },
                    new JObject { [PropertyNames.ClassKind] = "ElementDefinition", [PropertyNames.Iid] = TestElementDefinitionIid.ToString() }
                ]));

            var secondIteration = this.GetIteration(EngineeringModelIid, second.IterationIid);
            Assert.That(secondIteration.Things.Where(x => x[PropertyNames.ClassKind].Value<string>() is "ElementDefinition" or "ElementUsage"), Is.Empty);

            this.CreateIterationSetup(EngineeringModelSetupIid, second.IterationSetupIid);
            var fourth = this.CreateIterationSetup(EngineeringModelSetupIid, second.IterationSetupIid);

            var fourthIteration = this.GetIteration(EngineeringModelIid, fourth.IterationIid);

            AssertEquivalent(fourthIteration, secondIteration);
            Assert.That(fourthIteration.Things.Where(x => x[PropertyNames.ClassKind].Value<string>() is "ElementDefinition" or "ElementUsage"), Is.Empty);

            // the first iteration still holds its element definitions
            var firstIteration = this.GetIteration(EngineeringModelIid, FirstIterationIid);
            Assert.That(firstIteration.Contains(TestElementDefinitionIid) && firstIteration.Contains(TestTwoElementDefinitionIid), Is.True);
        }

        /// <summary>
        /// Asserts that the content of an iteration is equivalent to the expected content and has no duplicate things.
        /// A thing with more than one open insert audit entry is returned twice by the server.
        /// </summary>
        /// <param name="actual">
        /// The actual <see cref="IterationContent"/>
        /// </param>
        /// <param name="expected">
        /// The expected <see cref="IterationContent"/>
        /// </param>
        private static void AssertEquivalent(IterationContent actual, IterationContent expected)
        {
            var duplicateIids = actual.Iids.GroupBy(x => x).Where(x => x.Count() > 1).Select(x => x.Key).ToList();

            Assert.That(duplicateIids, Is.Empty, "the iteration contains duplicate things");

            var differences = actual.DifferencesWith(expected);

            Assert.That(differences, Is.Empty, string.Join(Environment.NewLine, differences));
        }

        /// <summary>
        /// Creates an ElementDefinition, renames an ElementDefinition and deletes an ElementUsage in an iteration
        /// </summary>
        /// <param name="iterationIid">
        /// The iid of the iteration
        /// </param>
        /// <param name="client">
        /// The <see cref="Net.WebClient"/> that makes the changes, the admin client when null
        /// </param>
        /// <returns>
        /// The iid of the created ElementDefinition
        /// </returns>
        private Guid MakeChanges(Guid iterationIid, WebClient client = null)
        {
            var elementDefinitionIid = Guid.NewGuid();

            this.Post(client ?? this.WebClient, IterationUri(EngineeringModelIid, iterationIid), PostBody(
                delete: [new JObject { [PropertyNames.ClassKind] = "ElementUsage", [PropertyNames.Iid] = TestElementUsageTwoIid.ToString() }],
                create: [ElementDefinition(elementDefinitionIid, "AddedElementDefinition", TestDomainIid)],
                update:
                [
                    IterationElementUpdate(iterationIid, elementDefinitionIid),
                    new JObject { [PropertyNames.ClassKind] = "ElementDefinition", [PropertyNames.Iid] = TestTwoElementDefinitionIid.ToString(), [PropertyNames.Name] = "Renamed in a later iteration" }
                ]));

            return elementDefinitionIid;
        }

        /// <summary>
        /// Creates a new IterationSetup, and therefore a new Iteration, from a source IterationSetup
        /// </summary>
        /// <param name="engineeringModelSetupIid">
        /// The iid of the EngineeringModelSetup that contains the IterationSetup
        /// </param>
        /// <param name="sourceIterationSetupIid">
        /// The iid of the source IterationSetup
        /// </param>
        /// <returns>
        /// The <see cref="IterationSetupInfo"/> of the created IterationSetup
        /// </returns>
        private IterationSetupInfo CreateIterationSetup(Guid engineeringModelSetupIid, Guid sourceIterationSetupIid)
        {
            var iterationSetupIid = Guid.NewGuid();
            var iterationIid = Guid.NewGuid();

            var result = this.Post(this.WebClient, this.SiteDirectoryUri(), PostBody(
                create:
                [
                    new JObject
                    {
                        [PropertyNames.ClassKind] = "IterationSetup",
                        [PropertyNames.Iid] = iterationSetupIid.ToString(),
                        [PropertyNames.RevisionNumber] = 0,
                        [PropertyNames.IterationNumber] = 0,
                        [PropertyNames.IterationIid] = iterationIid.ToString(),
                        [PropertyNames.Description] = $"created from {sourceIterationSetupIid}",
                        [PropertyNames.SourceIterationSetup] = sourceIterationSetupIid.ToString(),
                        [PropertyNames.FrozenOn] = null,
                        [PropertyNames.IsDeleted] = false,
                        [PropertyNames.CreatedOn] = DateTime.UtcNow.ToString("o")
                    }
                ],
                update:
                [
                    new JObject
                    {
                        [PropertyNames.ClassKind] = "EngineeringModelSetup",
                        [PropertyNames.Iid] = engineeringModelSetupIid.ToString(),
                        [PropertyNames.IterationSetup] = new JArray(iterationSetupIid.ToString())
                    }
                ]));

            var iterationSetup = result.Cast<JObject>().Single(x => x[PropertyNames.Iid].Value<string>() == iterationSetupIid.ToString());

            return new IterationSetupInfo(iterationSetupIid, iterationIid, iterationSetup[PropertyNames.IterationNumber].Value<int>());
        }

        /// <summary>
        /// Creates a Person that participates in the seed model with all domains
        /// </summary>
        /// <param name="shortName">
        /// The short name of the Person, also used as given name
        /// </param>
        /// <param name="password">
        /// The password of the Person
        /// </param>
        /// <returns>
        /// A <see cref="Net.WebClient"/> authenticated as the new Person and the iid of the Person
        /// </returns>
        private (WebClient Client, Guid PersonIid) CreateParticipant(string shortName, string password)
        {
            var personIid = Guid.NewGuid();
            var participantIid = Guid.NewGuid();

            this.Post(this.WebClient, this.SiteDirectoryUri(), PostBody(
                create:
                [
                    new JObject
                    {
                        [PropertyNames.ClassKind] = "Person",
                        [PropertyNames.Iid] = personIid.ToString(),
                        [PropertyNames.RevisionNumber] = 0,
                        [PropertyNames.ShortName] = shortName,
                        [PropertyNames.GivenName] = shortName,
                        [PropertyNames.Surname] = "Doe",
                        ["password"] = password,
                        [PropertyNames.Role] = PersonRoleIid.ToString(),
                        [PropertyNames.DefaultDomain] = AdditionalDomainIid.ToString(),
                        [PropertyNames.IsActive] = true,
                        [PropertyNames.IsDeprecated] = false,
                        [PropertyNames.Organization] = null,
                        [PropertyNames.OrganizationalUnit] = null,
                        [PropertyNames.DefaultEmailAddress] = null,
                        [PropertyNames.DefaultTelephoneNumber] = null,
                        [PropertyNames.EmailAddress] = new JArray(),
                        [PropertyNames.TelephoneNumber] = new JArray(),
                        [PropertyNames.UserPreference] = new JArray()
                    },
                    new JObject
                    {
                        [PropertyNames.ClassKind] = "Participant",
                        [PropertyNames.Iid] = participantIid.ToString(),
                        [PropertyNames.RevisionNumber] = 0,
                        [PropertyNames.Person] = personIid.ToString(),
                        [PropertyNames.Role] = ParticipantRoleIid.ToString(),
                        [PropertyNames.Domain] = new JArray(TestDomainIid.ToString(), AdditionalDomainIid.ToString()),
                        [PropertyNames.SelectedDomain] = AdditionalDomainIid.ToString(),
                        [PropertyNames.IsActive] = true
                    }
                ],
                update:
                [
                    new JObject { [PropertyNames.ClassKind] = "SiteDirectory", [PropertyNames.Iid] = SiteDirectoryIid.ToString(), [PropertyNames.Person] = new JArray(personIid.ToString()) },
                    new JObject { [PropertyNames.ClassKind] = "EngineeringModelSetup", [PropertyNames.Iid] = EngineeringModelSetupIid.ToString(), [PropertyNames.Participant] = new JArray(participantIid.ToString()) }
                ]));

            return (new WebClient(shortName, password), personIid);
        }

        /// <summary>
        /// Creates a new EngineeringModelSetup without source, which creates a model with an empty first iteration
        /// </summary>
        /// <returns>
        /// The iids of the created EngineeringModelSetup and of its EngineeringModel
        /// </returns>
        private (Guid EngineeringModelSetupIid, Guid EngineeringModelIid) CreateEmptyEngineeringModel()
        {
            var engineeringModelSetupIid = Guid.NewGuid();
            var engineeringModelIid = Guid.NewGuid();
            var modelReferenceDataLibraryIid = Guid.NewGuid();

            this.Post(this.WebClient, this.SiteDirectoryUri(), PostBody(
                create:
                [
                    new JObject
                    {
                        [PropertyNames.ClassKind] = "EngineeringModelSetup",
                        [PropertyNames.Iid] = engineeringModelSetupIid.ToString(),
                        [PropertyNames.RevisionNumber] = 0,
                        [PropertyNames.EngineeringModelIid] = engineeringModelIid.ToString(),
                        [PropertyNames.Name] = "Empty Model",
                        [PropertyNames.ShortName] = "EmptyModel",
                        [PropertyNames.Kind] = "STUDY_MODEL",
                        [PropertyNames.StudyPhase] = "PREPARATION_PHASE",
                        [PropertyNames.SourceEngineeringModelSetupIid] = null,
                        [PropertyNames.RequiredRdl] = new JArray(modelReferenceDataLibraryIid.ToString()),
                        [PropertyNames.ActiveDomain] = new JArray(),
                        [PropertyNames.Participant] = new JArray(),
                        [PropertyNames.IterationSetup] = new JArray(),
                        [PropertyNames.Alias] = new JArray(),
                        [PropertyNames.Definition] = new JArray(),
                        [PropertyNames.HyperLink] = new JArray()
                    },
                    new JObject
                    {
                        [PropertyNames.ClassKind] = "ModelReferenceDataLibrary",
                        [PropertyNames.Iid] = modelReferenceDataLibraryIid.ToString(),
                        [PropertyNames.RevisionNumber] = 0,
                        [PropertyNames.Name] = "Empty Model RDL",
                        [PropertyNames.ShortName] = "EmptyModelRDL",
                        [PropertyNames.RequiredRdl] = SiteReferenceDataLibraryIid.ToString(),
                        [PropertyNames.Alias] = new JArray(),
                        [PropertyNames.BaseQuantityKind] = new JArray(),
                        [PropertyNames.BaseUnit] = new JArray(),
                        [PropertyNames.Constant] = new JArray(),
                        [PropertyNames.DefinedCategory] = new JArray(),
                        [PropertyNames.Definition] = new JArray(),
                        [PropertyNames.FileType] = new JArray(),
                        [PropertyNames.Glossary] = new JArray(),
                        [PropertyNames.HyperLink] = new JArray(),
                        [PropertyNames.ParameterType] = new JArray(),
                        [PropertyNames.ReferenceSource] = new JArray(),
                        [PropertyNames.Rule] = new JArray(),
                        [PropertyNames.Scale] = new JArray(),
                        [PropertyNames.Unit] = new JArray(),
                        [PropertyNames.UnitPrefix] = new JArray()
                    }
                ],
                update: [new JObject { [PropertyNames.ClassKind] = "SiteDirectory", [PropertyNames.Iid] = SiteDirectoryIid.ToString(), [PropertyNames.Model] = new JArray(engineeringModelSetupIid.ToString()) }]));

            return (engineeringModelSetupIid, engineeringModelIid);
        }

        /// <summary>
        /// Gets the content of an iteration with a deep GET
        /// </summary>
        /// <param name="engineeringModelIid">
        /// The iid of the EngineeringModel
        /// </param>
        /// <param name="iterationIid">
        /// The iid of the Iteration
        /// </param>
        /// <returns>
        /// The <see cref="IterationContent"/>
        /// </returns>
        private IterationContent GetIteration(Guid engineeringModelIid, Guid iterationIid)
        {
            return new IterationContent(this.WebClient.GetDto(IterationUri(engineeringModelIid, iterationIid, true)));
        }

        /// <summary>
        /// Performs a POST request
        /// </summary>
        /// <param name="client">
        /// The <see cref="Net.WebClient"/> that performs the request
        /// </param>
        /// <param name="uri">
        /// The <see cref="Uri"/> to POST to
        /// </param>
        /// <param name="postBody">
        /// The body with the _delete, _create and _update parts
        /// </param>
        /// <returns>
        /// The returned things
        /// </returns>
        private JArray Post(WebClient client, Uri uri, JObject postBody)
        {
            return client.PostDto(uri, postBody.ToString(Formatting.None));
        }

        /// <summary>
        /// Gets the <see cref="Uri"/> of the SiteDirectory of the seed
        /// </summary>
        /// <returns>
        /// The <see cref="Uri"/>
        /// </returns>
        private Uri SiteDirectoryUri()
        {
            return new Uri($"{this.Settings.Hostname}/SiteDirectory/{SiteDirectoryIid}");
        }

        /// <summary>
        /// Gets the <see cref="Uri"/> of an iteration
        /// </summary>
        /// <param name="engineeringModelIid">
        /// The iid of the EngineeringModel
        /// </param>
        /// <param name="iterationIid">
        /// The iid of the Iteration
        /// </param>
        /// <param name="deep">
        /// A value indicating whether the GET returns the whole content of the iteration
        /// </param>
        /// <returns>
        /// The <see cref="Uri"/>
        /// </returns>
        private Uri IterationUri(Guid engineeringModelIid, Guid iterationIid, bool deep = false)
        {
            return new Uri($"{this.Settings.Hostname}/EngineeringModel/{engineeringModelIid}/iteration/{iterationIid}{(deep ? "?extent=deep" : string.Empty)}");
        }

        /// <summary>
        /// Serializes things to one line per thing, sorted, so that two responses can be compared
        /// </summary>
        /// <param name="things">
        /// The things
        /// </param>
        /// <returns>
        /// The sorted JSON
        /// </returns>
        private static string ToSortedJson(JArray things)
        {
            return string.Join(Environment.NewLine, things.Select(x => x.ToString(Formatting.None)).OrderBy(x => x, StringComparer.Ordinal));
        }

        /// <summary>
        /// Creates a POST body
        /// </summary>
        /// <param name="delete">
        /// The things to delete
        /// </param>
        /// <param name="create">
        /// The things to create
        /// </param>
        /// <param name="update">
        /// The things to update
        /// </param>
        /// <returns>
        /// The POST body
        /// </returns>
        private static JObject PostBody(IEnumerable<JObject> delete = null, IEnumerable<JObject> create = null, IEnumerable<JObject> update = null)
        {
            return new JObject
            {
                ["_delete"] = new JArray(delete ?? []),
                ["_create"] = new JArray(create ?? []),
                ["_update"] = new JArray(update ?? [])
            };
        }

        /// <summary>
        /// Creates the update that adds an ElementDefinition to an Iteration
        /// </summary>
        /// <param name="iterationIid">
        /// The iid of the Iteration
        /// </param>
        /// <param name="elementDefinitionIid">
        /// The iid of the ElementDefinition
        /// </param>
        /// <returns>
        /// The update
        /// </returns>
        private static JObject IterationElementUpdate(Guid iterationIid, Guid elementDefinitionIid)
        {
            return new JObject { [PropertyNames.ClassKind] = "Iteration", [PropertyNames.Iid] = iterationIid.ToString(), [PropertyNames.Element] = new JArray(elementDefinitionIid.ToString()) };
        }

        /// <summary>
        /// Creates an ElementDefinition
        /// </summary>
        /// <param name="iid">
        /// The iid of the ElementDefinition
        /// </param>
        /// <param name="shortName">
        /// The short name, also used as name
        /// </param>
        /// <param name="owner">
        /// The iid of the owning DomainOfExpertise
        /// </param>
        /// <param name="containedElements">
        /// The iids of the contained ElementUsages
        /// </param>
        /// <returns>
        /// The ElementDefinition
        /// </returns>
        private static JObject ElementDefinition(Guid iid, string shortName, Guid owner, params Guid[] containedElements)
        {
            return new JObject
            {
                [PropertyNames.ClassKind] = "ElementDefinition",
                [PropertyNames.Iid] = iid.ToString(),
                [PropertyNames.RevisionNumber] = 0,
                [PropertyNames.ShortName] = shortName,
                [PropertyNames.Name] = shortName,
                [PropertyNames.Owner] = owner.ToString(),
                [PropertyNames.Category] = new JArray(),
                [PropertyNames.HyperLink] = new JArray(),
                [PropertyNames.Definition] = new JArray(),
                [PropertyNames.Alias] = new JArray(),
                [PropertyNames.ReferencedElement] = new JArray(),
                [PropertyNames.ParameterGroup] = new JArray(),
                [PropertyNames.Parameter] = new JArray(),
                [PropertyNames.ContainedElement] = new JArray(containedElements.Select(x => x.ToString()))
            };
        }

        /// <summary>
        /// Creates an ElementUsage
        /// </summary>
        /// <param name="iid">
        /// The iid of the ElementUsage
        /// </param>
        /// <param name="shortName">
        /// The short name, also used as name
        /// </param>
        /// <param name="owner">
        /// The iid of the owning DomainOfExpertise
        /// </param>
        /// <param name="elementDefinitionIid">
        /// The iid of the used ElementDefinition
        /// </param>
        /// <returns>
        /// The ElementUsage
        /// </returns>
        private static JObject ElementUsage(Guid iid, string shortName, Guid owner, Guid elementDefinitionIid)
        {
            return new JObject
            {
                [PropertyNames.ClassKind] = "ElementUsage",
                [PropertyNames.Iid] = iid.ToString(),
                [PropertyNames.RevisionNumber] = 0,
                [PropertyNames.ShortName] = shortName,
                [PropertyNames.Name] = shortName,
                [PropertyNames.Owner] = owner.ToString(),
                [PropertyNames.ElementDefinition] = elementDefinitionIid.ToString(),
                [PropertyNames.InterfaceEnd] = "NONE",
                [PropertyNames.ExcludeOption] = new JArray(),
                [PropertyNames.Category] = new JArray(),
                [PropertyNames.ParameterOverride] = new JArray(),
                [PropertyNames.HyperLink] = new JArray(),
                [PropertyNames.Definition] = new JArray(),
                [PropertyNames.Alias] = new JArray()
            };
        }

        /// <summary>
        /// The identification of a created IterationSetup and its Iteration
        /// </summary>
        /// <param name="IterationSetupIid">
        /// The iid of the IterationSetup
        /// </param>
        /// <param name="IterationIid">
        /// The iid of the Iteration
        /// </param>
        /// <param name="IterationNumber">
        /// The iteration number assigned by the server
        /// </param>
        private sealed record IterationSetupInfo(Guid IterationSetupIid, Guid IterationIid, int IterationNumber);
    }
}
