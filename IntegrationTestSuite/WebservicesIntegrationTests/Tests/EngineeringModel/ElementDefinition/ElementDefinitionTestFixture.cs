// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ElementDefinitionTestFixture.cs" company="Starion Group S.A.">
//
//   Copyright 2016-2025 Starion Group S.A.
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

    using Newtonsoft.Json.Linq;

    using NUnit.Framework;

    [TestFixture]
    public class ElementDefinitionTestFixture : WebClientTestFixtureBaseWithDatabaseRestore
    {
        [Test]
        [Category("POST")]
        public void VerifyThatADomainExpertUserCanCreateAnElementDefinition()
        {
            SiteDirectoryTestFixture.AddDomainExpertUserJane(this, out var userName, out var passWord);
            this.CreateNewWebClientForUser(userName, passWord);

            var iterationUri = new Uri($"{this.Settings.Hostname}/EngineeringModel/9ec982e4-ef72-4953-aa85-b158a95d8d56/iteration/e163c5ad-f32b-4387-b805-f4b34600bc2c");
            var postBodyPath = this.GetPath("Tests/EngineeringModel/ElementDefinition/PostNewElementDefinitionForDomainExpertUser.json");

            var postBody = base.GetJsonFromFile(postBodyPath);
            var jArray = this.WebClient.PostDto(iterationUri, postBody);

            Assert.That(jArray.Count, Is.EqualTo(4));

            var engineeringModel = jArray.Single(x => (string)x[PropertyNames.Iid] == "9ec982e4-ef72-4953-aa85-b158a95d8d56");
            Assert.That((int)engineeringModel[PropertyNames.RevisionNumber], Is.EqualTo(2));

            var iteration = jArray.Single(x => (string)x[PropertyNames.Iid] == "e163c5ad-f32b-4387-b805-f4b34600bc2c");
            Assert.That((int)iteration[PropertyNames.RevisionNumber], Is.EqualTo(2));

            var elementDefinition = jArray.Single(x => (string)x[PropertyNames.Iid] == "f959dc33-58ff-4b6f-a3b0-d265690b4085");
            Assert.That((int)elementDefinition[PropertyNames.RevisionNumber], Is.EqualTo(2));
        }
        
        [Test]
        [Category("GET")]
        public void VerifyThatExpectedElementDefinitionIsReturnedFromWebApi()
        {
            // define the URI on which to perform a GET request 
            var elementDefinitionUri = new Uri($"{this.Settings.Hostname}/EngineeringModel/9ec982e4-ef72-4953-aa85-b158a95d8d56/iteration/e163c5ad-f32b-4387-b805-f4b34600bc2c/element");

            // get a response from the data-source as a JArray (JSON Array)
            var jArray = this.WebClient.GetDto(elementDefinitionUri);

            // check if there are only two ElementDefinition object 
            Assert.That(jArray.Count, Is.EqualTo(2));

            ElementDefinitionTestFixture.VerifyProperties(jArray);
        }

        [Test]
        [Category("GET")]
        public void VerifyThatExpectedElementDefinitionWithContainerIsReturnedFromWebApi()
        {
            // define the URI on which to perform a GET request
            var elementDefinitionUri = new Uri($"{this.Settings.Hostname}/EngineeringModel/9ec982e4-ef72-4953-aa85-b158a95d8d56/iteration/e163c5ad-f32b-4387-b805-f4b34600bc2c/element?includeAllContainers=true");

            // get a response from the data-source as a JArray (JSON Array)
            var jArray = this.WebClient.GetDto(elementDefinitionUri);

            // check if there are 4 objects
            Assert.That(jArray.Count, Is.EqualTo(4));

            // get a specific Iteration from the result by it's unique id
            var iteration = jArray.Single(x => (string)x[PropertyNames.Iid] == "e163c5ad-f32b-4387-b805-f4b34600bc2c");
            IterationTestFixture.VerifyProperties(iteration);

            ElementDefinitionTestFixture.VerifyProperties(jArray);
        }

        // The given test is prepared for a development server 
        // and is not eligible for the current data
        [Test]
        [Category("POST")]
        public void VerifyThatCategoryDeletionFromElementDefinitionCanBeDoneFromWebApi()
        {
            var iterationUri = new Uri($"{this.Settings.Hostname}/EngineeringModel/9ec982e4-ef72-4953-aa85-b158a95d8d56/iteration/e163c5ad-f32b-4387-b805-f4b34600bc2c");
            var postBodyPath = this.GetPath("Tests/EngineeringModel/ElementDefinition/POSTDeleteCategory.json");

            var postBody = this.GetJsonFromFile(postBodyPath);
            var jArray = this.WebClient.PostDto(iterationUri, postBody);

            // check if there are 2 objects
            Assert.That(jArray.Count, Is.EqualTo(3));

            // get a specific EngineeringModel from the result by it's unique id
            var engineeeringModel = jArray.Single(
                x => (string)x[PropertyNames.Iid] == "9ec982e4-ef72-4953-aa85-b158a95d8d56");
            Assert.That((int)engineeeringModel[PropertyNames.RevisionNumber], Is.EqualTo(2));

            // get a specific ElementDefinition from the result by it's unique id
            var elementDefinition = jArray.Single(
                x => (string)x[PropertyNames.Iid] == "f73860b2-12f0-43e4-b8b2-c81862c0a159");
            Assert.That((int)elementDefinition[PropertyNames.RevisionNumber], Is.EqualTo(2));
            var expectedCategories = new string[] { };
            var categoriesArray = (JArray)elementDefinition[PropertyNames.Category];
            IList<string> categories = categoriesArray.Select(x => (string)x).ToList();
            Assert.That(categories, Is.EquivalentTo(expectedCategories));
        }

        [Test]
        [Category("POST")]
        public void VerifyThatParameterDeletionAsInstanceFromElementDefinitionCanBeDoneFromWebApi()
        {
            var iterationUri = new Uri($"{this.Settings.Hostname}/EngineeringModel/9ec982e4-ef72-4953-aa85-b158a95d8d56/iteration/e163c5ad-f32b-4387-b805-f4b34600bc2c");
            var postBodyPath = this.GetPath("Tests/EngineeringModel/ElementDefinition/PostDeleteParameterAsInstance.json");

            var postBody = this.GetJsonFromFile(postBodyPath);
            var jArray = this.WebClient.PostDto(iterationUri, postBody);

            // check if there are 2 objects
            Assert.That (jArray.Count, Is.EqualTo(3));

            // get a specific EngineeringModel from the result by it's unique id
            var engineeeringModel = jArray.Single(
                x => (string)x[PropertyNames.Iid] == "9ec982e4-ef72-4953-aa85-b158a95d8d56");
            Assert.That((int)engineeeringModel[PropertyNames.RevisionNumber], Is.EqualTo(2));

            // get a specific ElementDefinition from the result by it's unique id
            var elementDefinition = jArray.Single(
                x => (string)x[PropertyNames.Iid] == "f73860b2-12f0-43e4-b8b2-c81862c0a159");
            Assert.That((int)elementDefinition[PropertyNames.RevisionNumber], Is.EqualTo(2));
            var expectedParameters = new[]
                                         {
                                             "6c5aff74-f983-4aa8-a9d6-293b3429307c"
                                         };
            var parametersArray = (JArray)elementDefinition[PropertyNames.Parameter];
            IList<string> parameters = parametersArray.Select(x => (string)x).ToList();
            Assert.That(parameters, Is.EquivalentTo(expectedParameters));

            // define the URI on which to perform a GET request 
            var parameterUri = new Uri($"{this.Settings.Hostname}/EngineeringModel/9ec982e4-ef72-4953-aa85-b158a95d8d56/iteration/e163c5ad-f32b-4387-b805-f4b34600bc2c/element/f73860b2-12f0-43e4-b8b2-c81862c0a159/parameter/3f05483f-66ff-4f21-bc76-45956779f66e");
            Assert.That(() => this.WebClient.GetDto(parameterUri), Throws.Exception.TypeOf<System.Net.WebException>());
        }

        [Test]
        [Category("POST")]
        public void VerifyThatParameterDeletionAsPropertyFromElementDefinitionCanBeDoneFromWebApi()
        {
            var iterationUri = new Uri($"{this.Settings.Hostname}/EngineeringModel/9ec982e4-ef72-4953-aa85-b158a95d8d56/iteration/e163c5ad-f32b-4387-b805-f4b34600bc2c");
            var postBodyPath = this.GetPath("Tests/EngineeringModel/ElementDefinition/PostDeleteParameterAsProperty.json");

            var postBody = this.GetJsonFromFile(postBodyPath);
            var jArray = this.WebClient.PostDto(iterationUri, postBody);
            
            // check if there are 2 objects
            Assert.That(jArray.Count, Is.EqualTo(3));

            // get a specific EngineeringModel from the result by it's unique id
            var engineeeringModel = jArray.Single(
                x => (string)x[PropertyNames.Iid] == "9ec982e4-ef72-4953-aa85-b158a95d8d56");
            Assert.That((int)engineeeringModel[PropertyNames.RevisionNumber], Is.EqualTo(2));

            // get a specific ElementDefinition from the result by it's unique id
            var elementDefinition = jArray.Single(
                x => (string)x[PropertyNames.Iid] == "f73860b2-12f0-43e4-b8b2-c81862c0a159");
            Assert.That((int)elementDefinition[PropertyNames.RevisionNumber], Is.EqualTo(2));
            var expectedParameters = new[]
                                         {
                                             "6c5aff74-f983-4aa8-a9d6-293b3429307c"
                                         };
            var parametersArray = (JArray)elementDefinition[PropertyNames.Parameter];
            IList<string> parameters = parametersArray.Select(x => (string)x).ToList();
            Assert.That(parameters, Is.EquivalentTo(expectedParameters));

            // define the URI on which to perform a GET request 
            var parameterUri = new Uri($"{this.Settings.Hostname}/EngineeringModel/9ec982e4-ef72-4953-aa85-b158a95d8d56/iteration/e163c5ad-f32b-4387-b805-f4b34600bc2c/element/f73860b2-12f0-43e4-b8b2-c81862c0a159/parameter/3f05483f-66ff-4f21-bc76-45956779f66e");
            Assert.That(() => this.WebClient.GetDto(parameterUri), Throws.Exception.TypeOf<System.Net.WebException>());
        }

        [Test]
        [Category("POST")]
        public void VerifyThatAnElementDefinitionCanBeCreatedWithWaitTimeWithWebApi()
        {
            // a POST that completes within the wait time answers like a POST without wait time
            var iterationUri = new Uri($"{this.Settings.Hostname}/EngineeringModel/9ec982e4-ef72-4953-aa85-b158a95d8d56/iteration/e163c5ad-f32b-4387-b805-f4b34600bc2c?waitTime=30");
            var postBodyPath = this.GetPath("Tests/EngineeringModel/ElementDefinition/PostNewElementDefinition.json");

            var postBody = base.GetJsonFromFile(postBodyPath);
            var jArray = this.WebClient.PostDto(iterationUri, postBody);

            var engineeringModel = jArray.Single(x => (string)x[PropertyNames.Iid] == "9ec982e4-ef72-4953-aa85-b158a95d8d56");
            Assert.That((int)engineeringModel[PropertyNames.RevisionNumber], Is.EqualTo(2));

            var elementDefinition = jArray.Single(x => (string)x[PropertyNames.Iid] == "f959dc33-58ff-4b6f-a3b0-d265690b4084");

            Assert.Multiple(() =>
            {
                Assert.That((string)elementDefinition[PropertyNames.ClassKind], Is.EqualTo("ElementDefinition"));
                Assert.That((string)elementDefinition[PropertyNames.Name], Is.EqualTo("Test Element Definition"));
                Assert.That((int)elementDefinition[PropertyNames.RevisionNumber], Is.EqualTo(2));
            });

            // the ElementDefinition has been stored
            var elementDefinitionUri = new Uri($"{this.Settings.Hostname}/EngineeringModel/9ec982e4-ef72-4953-aa85-b158a95d8d56/iteration/e163c5ad-f32b-4387-b805-f4b34600bc2c/element/f959dc33-58ff-4b6f-a3b0-d265690b4084");
            jArray = this.WebClient.GetDto(elementDefinitionUri);

            var storedElementDefinition = jArray.Single(x => (string)x[PropertyNames.Iid] == "f959dc33-58ff-4b6f-a3b0-d265690b4084");
            Assert.That((string)storedElementDefinition[PropertyNames.Name], Is.EqualTo("Test Element Definition"));
        }

        [Category("POST")]
        [TestCase("")]
        [TestCase("&waitTime=30")]
        public void VerifyThatAPostWithRevisionNumberReturnsTheChangesSinceThatRevisionWithWebApi(string otherQueryParameters)
        {
            // the first POST creates an ElementDefinition in revision 2 of the EngineeringModel
            var iterationUri = new Uri($"{this.Settings.Hostname}/EngineeringModel/9ec982e4-ef72-4953-aa85-b158a95d8d56/iteration/e163c5ad-f32b-4387-b805-f4b34600bc2c");
            var postBody = this.GetJsonFromFile(this.GetPath("Tests/EngineeringModel/ElementDefinition/PostNewElementDefinition.json"));

            this.WebClient.PostDto(iterationUri, postBody);

            // the second POST says that the client has revision 1, so the response holds everything that has changed
            // since revision 1: what the first POST changed as well as what this POST changes
            var secondElementDefinitionIids = CreateIids(1);
            var iterationWithRevisionUri = new Uri($"{this.Settings.Hostname}/EngineeringModel/9ec982e4-ef72-4953-aa85-b158a95d8d56/iteration/e163c5ad-f32b-4387-b805-f4b34600bc2c?revisionNumber=1{otherQueryParameters}");

            var jArray = this.WebClient.PostDto(iterationWithRevisionUri, CreateBulkElementDefinitionPostBody(secondElementDefinitionIids, withUnknownCategory: false));

            var engineeringModel = jArray.Single(x => (string)x[PropertyNames.Iid] == "9ec982e4-ef72-4953-aa85-b158a95d8d56");
            var firstElementDefinition = jArray.Single(x => (string)x[PropertyNames.Iid] == "f959dc33-58ff-4b6f-a3b0-d265690b4084");
            var secondElementDefinition = jArray.Single(x => (string)x[PropertyNames.Iid] == secondElementDefinitionIids[0]);

            Assert.Multiple(() =>
            {
                Assert.That((int)engineeringModel[PropertyNames.RevisionNumber], Is.EqualTo(3));
                Assert.That((int)firstElementDefinition[PropertyNames.RevisionNumber], Is.EqualTo(2), "the change of the first POST is in the response");
                Assert.That((int)secondElementDefinition[PropertyNames.RevisionNumber], Is.EqualTo(3));
            });
        }

        [Test]
        [Category("POST")]
        public void VerifyThatElementDefinitionsAreCreatedInTheBackgroundWhenThePostExceedsItsWaitTimeWithWebApi()
        {
            // creating this many ElementDefinitions in one POST takes well over a second, so the POST exceeds its
            // waitTime: it answers with its CometTask and the work continues in the background
            var elementDefinitionIids = CreateIids(BulkElementDefinitionCount);
            var iterationUri = new Uri($"{this.Settings.Hostname}/EngineeringModel/9ec982e4-ef72-4953-aa85-b158a95d8d56/iteration/e163c5ad-f32b-4387-b805-f4b34600bc2c?waitTime=1");

            var cometTask = this.WebClient.PostJson(iterationUri, CreateBulkElementDefinitionPostBody(elementDefinitionIids, withUnknownCategory: false));

            Assert.That((int)cometTask["statusKind"], Is.EqualTo(CometTaskStatusKind.Processing));

            var finishedTask = this.WaitForCometTaskToFinish((string)cometTask["id"], TimeSpan.FromMinutes(10));

            Assert.Multiple(() =>
            {
                Assert.That((int)finishedTask["statusKind"], Is.EqualTo(CometTaskStatusKind.Succeeded), finishedTask.ToString());
                Assert.That((int)finishedTask["revision"], Is.EqualTo(2));
                Assert.That(finishedTask["error"]?.Type, Is.EqualTo(JTokenType.Null));
            });

            // the ElementDefinitions have been stored
            Assert.That(this.GetElementDefinitionIids(), Is.SupersetOf(elementDefinitionIids));
        }

        [Test]
        [Category("POST")]
        public void VerifyThatAPostThatFailsAfterItsWaitTimeEndsWithAFailedTaskWithWebApi()
        {
            // the last ElementDefinition refers to a Category that does not exist; that is only detected when the
            // transaction is committed, after the wait time, so the failure can only be reported through the CometTask
            var elementDefinitionIids = CreateIids(BulkElementDefinitionCount);
            var iterationUri = new Uri($"{this.Settings.Hostname}/EngineeringModel/9ec982e4-ef72-4953-aa85-b158a95d8d56/iteration/e163c5ad-f32b-4387-b805-f4b34600bc2c?waitTime=1");

            var cometTask = this.WebClient.PostJson(iterationUri, CreateBulkElementDefinitionPostBody(elementDefinitionIids, withUnknownCategory: true));

            Assert.That((int)cometTask["statusKind"], Is.EqualTo(CometTaskStatusKind.Processing));

            var finishedTask = this.WaitForCometTaskToFinish((string)cometTask["id"], TimeSpan.FromMinutes(10));

            Assert.Multiple(() =>
            {
                Assert.That((int)finishedTask["statusKind"], Is.EqualTo(CometTaskStatusKind.Failed), finishedTask.ToString());
                Assert.That((string)finishedTask["error"], Is.Not.Empty);
            });

            // nothing has been stored
            Assert.That(this.GetElementDefinitionIids(), Has.None.AnyOf(elementDefinitionIids));
        }

        [Test]
        [Category("POST")]
        public void VerifyThatAnElementDefinitionCanBeCreatedWithWebApi()
        {
            var iterationUri = new Uri($"{this.Settings.Hostname}/EngineeringModel/9ec982e4-ef72-4953-aa85-b158a95d8d56/iteration/e163c5ad-f32b-4387-b805-f4b34600bc2c");
            var postBodyPath = this.GetPath("Tests/EngineeringModel/ElementDefinition/PostNewElementDefinition.json");

            var postBody = base.GetJsonFromFile(postBodyPath);
            var jArray = this.WebClient.PostDto(iterationUri, postBody);

            var engineeringModel = jArray.Single(x => (string)x[PropertyNames.Iid] == "9ec982e4-ef72-4953-aa85-b158a95d8d56");

            // Verify the amount of returned properties of the EngineeringModel
            Assert.That(engineeringModel.Children().Count(), Is.EqualTo(8));

            // Assert the properties of EngineeringModel have expected values
            var expectedIterations = new[] { "e163c5ad-f32b-4387-b805-f4b34600bc2c" };
            var iterationsArray = (JArray)engineeringModel[PropertyNames.Iteration];
            IList<string> iterations = iterationsArray.Select(x => (string)x).ToList();
            Assert.That(iterations, Is.EquivalentTo(expectedIterations));

            var logEntriesArray = (JArray)engineeringModel[PropertyNames.LogEntry];
            IList<string> logEntries = logEntriesArray.Select(x => (string)x).ToList();
            Assert.That(logEntries.Count, Is.EqualTo(2));

            var expectedCommonFileStores = new[] { "8e5ca9cc-3da8-4e66-9172-7c3b2464a59c" };
            var commonFileStoresArray = (JArray)engineeringModel[PropertyNames.CommonFileStore];
            IList<string> commonFileStores = commonFileStoresArray.Select(x => (string)x).ToList();
            Assert.That(commonFileStores, Is.EquivalentTo(expectedCommonFileStores));

            Assert.That((string)engineeringModel[PropertyNames.ClassKind], Is.EqualTo("EngineeringModel"));
            Assert.That((string)engineeringModel[PropertyNames.EngineeringModelSetup], Is.EqualTo("116f6253-89bb-47d4-aa24-d11d197e43c9"));
            Assert.That((string)engineeringModel[PropertyNames.Iid], Is.EqualTo("9ec982e4-ef72-4953-aa85-b158a95d8d56"));
            Assert.That((int)engineeringModel[PropertyNames.RevisionNumber], Is.EqualTo(2));

            // get a specific ElementDefinition from the result by it's unique id
            var elementDefinition = jArray.Single(x => (string)x[PropertyNames.Iid] == "f959dc33-58ff-4b6f-a3b0-d265690b4084");

            // verify the amount of returned properties 
            Assert.That(elementDefinition.Children().Count(), Is.EqualTo(14));

            // assert that the properties are what is expected
            Assert.That((string)elementDefinition[PropertyNames.Iid], Is.EqualTo("f959dc33-58ff-4b6f-a3b0-d265690b4084"));
            Assert.That((int)elementDefinition[PropertyNames.RevisionNumber], Is.EqualTo(2));
            Assert.That((string)elementDefinition[PropertyNames.ClassKind], Is.EqualTo("ElementDefinition"));
            Assert.That((string)elementDefinition[PropertyNames.Name], Is.EqualTo("Test Element Definition"));
            Assert.That((string)elementDefinition[PropertyNames.ShortName], Is.EqualTo("TestElementDefinition"));

            var expectedContainedElements = new string[] { };
            var containedElementsArray = (JArray)elementDefinition[PropertyNames.ContainedElement];
            IList<string> containedElements = containedElementsArray.Select(x => (string)x).ToList();
            Assert.That(containedElements, Is.EquivalentTo(expectedContainedElements));

            var expectedParameters = new string[] { };
            var parametersArray = (JArray)elementDefinition[PropertyNames.Parameter];
            IList<string> parameters = parametersArray.Select(x => (string)x).ToList();
            Assert.That(parameters, Is.EquivalentTo(expectedParameters));

            var expectedParameterGroups = new string[] { };
            var parameterGroupsArray = (JArray)elementDefinition[PropertyNames.ParameterGroup];
            IList<string> parameterGroups = parameterGroupsArray.Select(x => (string)x).ToList();
            Assert.That(parameterGroups, Is.EquivalentTo(expectedParameterGroups));

            var expectedreferencedElements = new string[] { };
            var referencedElementsArray = (JArray)elementDefinition[PropertyNames.ReferencedElement];
            IList<string> referencedElements = referencedElementsArray.Select(x => (string)x).ToList();
            Assert.That(referencedElements, Is.EquivalentTo(expectedreferencedElements));

            Assert.That((string)elementDefinition[PropertyNames.Owner], Is.EqualTo("0e92edde-fdff-41db-9b1d-f2e484f12535"));

            var expectedCategories = new string[] { };
            var categoriesArray = (JArray)elementDefinition[PropertyNames.Category];
            IList<string> categories = categoriesArray.Select(x => (string)x).ToList();
            Assert.That(categories, Is.EquivalentTo(expectedCategories));

            var expectedAliases = new string[] { };
            var aliasesArray = (JArray)elementDefinition[PropertyNames.Alias];
            IList<string> aliases = aliasesArray.Select(x => (string)x).ToList();
            Assert.That(aliases, Is.EquivalentTo(expectedAliases));

            var expectedDefinitions = new string[] { };
            var definitionsArray = (JArray)elementDefinition[PropertyNames.Definition];
            IList<string> definitions = definitionsArray.Select(x => (string)x).ToList();
            Assert.That(definitions, Is.EquivalentTo(expectedDefinitions));

            var expectedHyperlinks = new string[] { };
            var hyperlinksArray = (JArray)elementDefinition[PropertyNames.HyperLink];
            IList<string> h = hyperlinksArray.Select(x => (string)x).ToList();
            Assert.That(h, Is.EquivalentTo(expectedHyperlinks));
        }

        /// <summary>
        /// Verifies all properties of the ElementDefinitions
        /// </summary>
        /// <param name="jArray">
        /// The j array.
        /// </param>
        public static void VerifyProperties(JArray jArray)
        {
            // get a specific ElementDefinition from the result by it's unique id
            var elementDefinition = jArray.SingleOrDefault(
                x => (string)x[PropertyNames.Iid] == "f73860b2-12f0-43e4-b8b2-c81862c0a159");
            if (elementDefinition != null)
            {
                // verify the amount of returned properties 
                Assert.That(elementDefinition.Children().Count(), Is.EqualTo(14));

                // assert that the properties are what is expected
                Assert.That((string)elementDefinition[PropertyNames.Iid], Is.EqualTo("f73860b2-12f0-43e4-b8b2-c81862c0a159"));
                Assert.That((int)elementDefinition[PropertyNames.RevisionNumber], Is.EqualTo(1));
                Assert.That((string)elementDefinition[PropertyNames.ClassKind], Is.EqualTo("ElementDefinition"));

                Assert.That((string)elementDefinition[PropertyNames.Name], Is.EqualTo("Test Element Definition"));
                Assert.That((string)elementDefinition[PropertyNames.ShortName], Is.EqualTo("TestElementDefinition"));

                var expectedContainedElements = new string[] { };
                var containedElementsArray = (JArray)elementDefinition[PropertyNames.ContainedElement];
                IList<string> containedElements = containedElementsArray.Select(x => (string)x).ToList();
                Assert.That(containedElements, Is.EquivalentTo(expectedContainedElements));

                var expectedParameters = new[]
                                             {
                                                 "6c5aff74-f983-4aa8-a9d6-293b3429307c",
                                                 "3f05483f-66ff-4f21-bc76-45956779f66e"
                                             };
                var parametersArray = (JArray)elementDefinition[PropertyNames.Parameter];
                IList<string> parameters = parametersArray.Select(x => (string)x).ToList();
                Assert.That(parameters, Is.EquivalentTo(expectedParameters));

                var expectedParameterGroups = new[] { "b739b3c6-9cc0-4e64-9cc4-ef7463edf559" };
                var parameterGroupsArray = (JArray)elementDefinition[PropertyNames.ParameterGroup];
                IList<string> parameterGroups = parameterGroupsArray.Select(x => (string)x).ToList();
                Assert.That(parameterGroups, Is.EquivalentTo(expectedParameterGroups));

                var expectedreferencedElements = new string[] { };
                var referencedElementsArray = (JArray)elementDefinition[PropertyNames.ReferencedElement];
                IList<string> referencedElements = referencedElementsArray.Select(x => (string)x).ToList();
                Assert.That(referencedElements, Is.EquivalentTo(expectedreferencedElements));

                Assert.That((string)elementDefinition[PropertyNames.Owner], Is.EqualTo("0e92edde-fdff-41db-9b1d-f2e484f12535"));

                var expectedCategories = new[] { "cf059b19-235c-48be-87a3-9a8942c8e3e0" };
                var categoriesArray = (JArray)elementDefinition[PropertyNames.Category];
                IList<string> categories = categoriesArray.Select(x => (string)x).ToList();
                Assert.That(categories, Is.EquivalentTo(expectedCategories));

                var expectedAliases = new string[] { };
                var aliasesArray = (JArray)elementDefinition[PropertyNames.Alias];
                IList<string> aliases = aliasesArray.Select(x => (string)x).ToList();
                Assert.That(aliases, Is.EquivalentTo(expectedAliases));

                var expectedDefinitions = new string[] { };
                var definitionsArray = (JArray)elementDefinition[PropertyNames.Definition];
                IList<string> definitions = definitionsArray.Select(x => (string)x).ToList();
                Assert.That(definitions, Is.EquivalentTo(expectedDefinitions));

                var expectedHyperlinks = new string[] { };
                var hyperlinksArray = (JArray)elementDefinition[PropertyNames.HyperLink];
                IList<string> h = hyperlinksArray.Select(x => (string)x).ToList();
                Assert.That(h, Is.EquivalentTo(expectedHyperlinks));
            }

            // get a specific ElementDefinition from the result by it's unique id
            elementDefinition = jArray.SingleOrDefault(
                x => (string)x[PropertyNames.Iid] == "fe9295c5-af99-494e-86ff-e715837806ae");

            if (elementDefinition != null)
            {
                // verify the amount of returned properties 
                Assert.That(elementDefinition.Children().Count(), Is.EqualTo(14));

                // assert that the properties are what is expected
                Assert.That((string)elementDefinition[PropertyNames.Iid], Is.EqualTo("fe9295c5-af99-494e-86ff-e715837806ae"));
                Assert.That((int)elementDefinition[PropertyNames.RevisionNumber], Is.EqualTo(1));
                Assert.That((string)elementDefinition[PropertyNames.ClassKind], Is.EqualTo("ElementDefinition"));

                Assert.That((string)elementDefinition[PropertyNames.Name], Is.EqualTo("Test 2 Element Definition"));
                Assert.That((string)elementDefinition[PropertyNames.ShortName], Is.EqualTo("TestTwoElementDefinition"));

                var expectedContainedElements = new[]
                                                {
                                                    "75399754-ee45-4bca-b033-63e2019870d1",
                                                    "f95a1580-e533-4185-b520-208615780afe"
                                                };
                var containedElementsArray = (JArray)elementDefinition[PropertyNames.ContainedElement];
                var containedElements = containedElementsArray.Select(x => (string)x).ToList();
                Assert.That(containedElements, Is.EquivalentTo(expectedContainedElements));

                var expectedParameters = new string[] { };
                var parametersArray = (JArray)elementDefinition[PropertyNames.Parameter];
                var parameters = parametersArray.Select(x => (string)x).ToList();
                Assert.That(parameters, Is.EquivalentTo(expectedParameters));

                var expectedParameterGroups = new string[] { };
                var parameterGroupsArray = (JArray)elementDefinition[PropertyNames.ParameterGroup];
                var parameterGroups = parameterGroupsArray.Select(x => (string)x).ToList();
                Assert.That(parameterGroups, Is.EquivalentTo(expectedParameterGroups));

                var expectedreferencedElements = new string[] { };
                var referencedElementsArray = (JArray)elementDefinition[PropertyNames.ReferencedElement];
                var referencedElements = referencedElementsArray.Select(x => (string)x).ToList();
                Assert.That(referencedElements, Is.EquivalentTo(expectedreferencedElements));

                Assert.That((string)elementDefinition[PropertyNames.Owner], Is.EqualTo("0e92edde-fdff-41db-9b1d-f2e484f12535"));

                var expectedCategories = new string[] { };
                var categoriesArray = (JArray)elementDefinition[PropertyNames.Category];
                var categories = categoriesArray.Select(x => (string)x).ToList();
                Assert.That(categories, Is.EquivalentTo(expectedCategories));

                var expectedAliases = new string[] { };
                var aliasesArray = (JArray)elementDefinition[PropertyNames.Alias];
                var aliases = aliasesArray.Select(x => (string)x).ToList();
                Assert.That(aliases, Is.EquivalentTo(expectedAliases));

                var expectedDefinitions = new string[] { };
                var definitionsArray = (JArray)elementDefinition[PropertyNames.Definition];
                var definitions = definitionsArray.Select(x => (string)x).ToList();
                Assert.That(definitions, Is.EquivalentTo(expectedDefinitions));

                var expectedHyperlinks = new string[] { };
                var hyperlinksArray = (JArray)elementDefinition[PropertyNames.HyperLink];
                var h = hyperlinksArray.Select(x => (string)x).ToList();
                Assert.That(h, Is.EquivalentTo(expectedHyperlinks));
            }
        }

        /// <summary>
        /// The number of ElementDefinitions in the POST that exceeds its waitTime of 1 second. Creating them takes about
        /// 10 seconds on a developer machine
        /// </summary>
        private const int BulkElementDefinitionCount = 300;

        /// <summary>
        /// Creates new iids
        /// </summary>
        /// <param name="count">The number of iids</param>
        /// <returns>The iids</returns>
        private static string[] CreateIids(int count)
        {
            return Enumerable.Range(0, count).Select(_ => Guid.NewGuid().ToString()).ToArray();
        }

        /// <summary>
        /// Creates the body of a POST that creates ElementDefinitions in the iteration
        /// </summary>
        /// <param name="elementDefinitionIids">The iids of the ElementDefinitions</param>
        /// <param name="withUnknownCategory">Whether the last ElementDefinition refers to a Category that does not exist</param>
        /// <returns>The POST body</returns>
        private static string CreateBulkElementDefinitionPostBody(string[] elementDefinitionIids, bool withUnknownCategory)
        {
            var creates = new JArray();

            for (var i = 0; i < elementDefinitionIids.Length; i++)
            {
                var category = withUnknownCategory && i == elementDefinitionIids.Length - 1 ? new JArray(Guid.NewGuid().ToString()) : new JArray();

                creates.Add(new JObject
                {
                    ["iid"] = elementDefinitionIids[i],
                    ["classKind"] = "ElementDefinition",
                    ["revisionNumber"] = 0,
                    ["owner"] = "0e92edde-fdff-41db-9b1d-f2e484f12535",
                    ["category"] = category,
                    ["shortName"] = $"BulkElementDefinition{i}",
                    ["name"] = $"Bulk Element Definition {i}",
                    ["hyperLink"] = new JArray(),
                    ["definition"] = new JArray(),
                    ["alias"] = new JArray(),
                    ["referencedElement"] = new JArray(),
                    ["parameterGroup"] = new JArray(),
                    ["parameter"] = new JArray(),
                    ["containedElement"] = new JArray()
                });
            }

            var postBody = new JObject
            {
                ["_delete"] = new JArray(),
                ["_create"] = creates,
                ["_update"] = new JArray(new JObject
                {
                    ["classKind"] = "Iteration",
                    ["iid"] = "e163c5ad-f32b-4387-b805-f4b34600bc2c",
                    ["element"] = new JArray(elementDefinitionIids.Cast<object>().ToArray())
                })
            };

            return postBody.ToString();
        }

        /// <summary>
        /// Gets the iids of the ElementDefinitions in the iteration
        /// </summary>
        /// <returns>The iids</returns>
        private string[] GetElementDefinitionIids()
        {
            var elementsUri = new Uri($"{this.Settings.Hostname}/EngineeringModel/9ec982e4-ef72-4953-aa85-b158a95d8d56/iteration/e163c5ad-f32b-4387-b805-f4b34600bc2c/element");

            return this.WebClient.GetDto(elementsUri)
                .Where(x => (string)x[PropertyNames.ClassKind] == "ElementDefinition")
                .Select(x => (string)x[PropertyNames.Iid])
                .ToArray();
        }
    }
}
