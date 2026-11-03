using AB.Logger.Objects;
using NUnit.Framework;
using System.Collections.Generic;
using System.Configuration;
#if NETFRAMEWORK
using TestModelContext = AB.Logger.Test.abloggertestContext;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
#else
using AB.Logger.Test.Entity.Context;
using AB.Logger.Test.Entity.Models;
using TestModelContext = AB.Logger.Test.Entity.Context.abloggertestContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
#endif
using System.IO;
using System.Linq;
using System.Threading;

namespace AB.Logger.Test
{
    [TestFixture]
    public class ABLoggerSQLEntityTest
    {
        public TestModelContext context = null;
        private ABLoggerSQL loggersql = null;
        private ABLoggerSQLEntity loggersqlentity = null;
        private string database = "tst_abloggertest";

        public ABLoggerSQLEntityTest()
        {
#if !NETFRAMEWORK
            File.Copy($"{System.Reflection.Assembly.GetExecutingAssembly().Location}.config", ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None).FilePath, true);
#endif
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);

            //build test data
            string username = "username";
            string application = "ABLoggerSQL.Test";
            string module = "MainModule";

            loggersql = new ABLoggerSQLEntity(ConfigurationManager.AppSettings["loggerSQLConnectionString"], username, application, module, database, 30);
            loggersqlentity = new ABLoggerSQLEntity(ConfigurationManager.AppSettings["loggerSQLConnectionString"], username, application, module, database, 30);

            context = new TestModelContext();

            AddTestData();
        }

        public void ClearData()
        {
            context.poststotags.RemoveRange(context.poststotags);
            context.tags.RemoveRange(context.tags);
            context.comments.RemoveRange(context.comments);
            context.posts.RemoveRange(context.posts);
            context.blogs.RemoveRange(context.blogs);

            try
            {
                context.SaveChanges();
            }
            catch { }
        }

        public void AddTestData()
        {
            ClearData();

            List<ABLoggerSQLEntity.EntitiesToLogCollection> entitesToLog = null;

            blogs _blogs = null;
            posts _posts = null;
            comments _comments = null;
            tags _tags = null;
            poststotags _poststotags = null;

            //add blog
            _blogs = new blogs();
            _blogs.blogs_title = "Blog1";
            _blogs.blogs_description = "test description";
            context.blogs.Add(_blogs);

            //savechanges
            try
            {
                context.SaveChanges();
            }
            catch { }

            //add post
            _posts = new posts();
            _posts.blogs_id = context.blogs.Where(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _posts.posts_title = "Post1";
            _posts.posts_text = "test text 1";
            _posts.posts_username = "username";
            _posts.posts_email = "u1-sername@email.com";
            context.posts.Add(_posts);

            //savechanges and log
            entitesToLog = loggersqlentity.GetEntitiesToLog(context, ABLoggerSQLEntity.EntityStates.ALL, false).ToList();
            try
            {
                context.SaveChanges();
            }
            catch { }
            loggersqlentity.LogEntities(context, entitesToLog.ToArray());
            loggersqlentity.UpdateText(
                 loggersqlentity.GetLogs(
                     ABLoggerSQLEntityFrameworkHelper.GetEntityEntryTableName<posts>(context, _posts),
                     ABLoggerSQLEntity.SerializeWhereId(ABLoggerSQLEntityFrameworkHelper.GetEntityEntryKeyPairs<posts>(context, _posts))
                     ).Last()._idstring
                 , "Add");

            Thread.Sleep(1000);

            //edit post1
            _posts = context.posts.Where(a => a.posts_title == "Post1").FirstOrDefault();
            _posts.blogs_id = context.blogs.Where(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _posts.posts_email = "u2-sername@email.com";

            //savechanges and log
            entitesToLog = loggersqlentity.GetEntitiesToLog(context, ABLoggerSQLEntity.EntityStates.ALL, false).ToList();
            try
            {
                context.SaveChanges();
            }
            catch { }
            loggersqlentity.LogEntities(context, entitesToLog.ToArray());
            loggersqlentity.UpdateText(
                loggersqlentity.GetLogs(
                    ABLoggerSQLEntityFrameworkHelper.GetEntityEntryTableName<posts>(context, _posts),
                    ABLoggerSQLEntity.SerializeWhereId(ABLoggerSQLEntityFrameworkHelper.GetEntityEntryKeyPairs<posts>(context, _posts))
                    ).Last()._idstring
                , "Update 1");

            Thread.Sleep(1000);

            //edit post2
            _posts = context.posts.Where(a => a.posts_title == "Post1").FirstOrDefault();
            _posts.blogs_id = context.blogs.Where(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _posts.posts_email = "u3-sername@email.com";

            //savechanges and log
            entitesToLog = loggersqlentity.GetEntitiesToLog(context, ABLoggerSQLEntity.EntityStates.ALL, false).ToList();
            try
            {
                context.SaveChanges();
            }
            catch { }
            loggersqlentity.LogEntities(context, entitesToLog.ToArray());
            loggersqlentity.UpdateText(
                loggersqlentity.GetLogs(
                    ABLoggerSQLEntityFrameworkHelper.GetEntityEntryTableName<posts>(context, _posts),
                    ABLoggerSQLEntity.SerializeWhereId(ABLoggerSQLEntityFrameworkHelper.GetEntityEntryKeyPairs<posts>(context, _posts))
                    ).Last()._idstring
                , "Update 2");

            Thread.Sleep(1000);

            //add tags
            _tags = new tags();
            _tags.tags_name = "Tag1";
            context.tags.Add(_tags);
            _tags = new tags();
            _tags.tags_name = "Tag2";
            context.tags.Add(_tags);

            //savechanges and log
            entitesToLog = loggersqlentity.GetEntitiesToLog(context, ABLoggerSQLEntity.EntityStates.ALL, false).ToList();
            try
            {
                context.SaveChanges();
            }
            catch { }
            loggersqlentity.LogEntities(context, entitesToLog.ToArray());

            //add poststotags
            _poststotags = new poststotags();
            _poststotags.posts_id = context.posts.Where(a => a.posts_title == "Post1").FirstOrDefault().posts_id;
            _poststotags.tags_id = context.tags.Where(a => a.tags_name == "Tag1").FirstOrDefault().tags_id;
            context.poststotags.Add(_poststotags);
            _poststotags = new poststotags();
            _poststotags.posts_id = context.posts.Where(a => a.posts_title == "Post1").FirstOrDefault().posts_id;
            _poststotags.tags_id = context.tags.Where(a => a.tags_name == "Tag2").FirstOrDefault().tags_id;
            context.poststotags.Add(_poststotags);

            //add comments
            _comments = new comments();
            _comments.posts_id = context.posts.Where(a => a.posts_title == "Post1").FirstOrDefault().posts_id;
            _comments.comments_text = "test text 1";
            _comments.comments_username = "username";
            _comments.comments_email = "username@email.com";
            context.comments.Add(_comments);

            //savechanges and log
            entitesToLog = loggersqlentity.GetEntitiesToLog(context, ABLoggerSQLEntity.EntityStates.ALL, false).ToList();
            try
            {
                context.SaveChanges();
            }
            catch { }
            loggersqlentity.LogEntities(context, entitesToLog.ToArray());
        }

        [Test]
        public void SerializeWhereId1()
        {
            string expected = "{ \"xx\" : \"111\" }";
            string actual = ABLoggerSQLEntity.SerializeWhereId(new Dictionary<string, object>() { { "xx", "111" } });

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void DeserializeWhereId1()
        {
            IDictionary<string, object> expected = new Dictionary<string, object>() { { "xx", "111" } };
            IDictionary<string, object> actual = ABLoggerSQLEntity.DeserializeWhereId("{\"xx\":\"111\"}");

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void SerializeEntity1()
        {
            int blogs_id = context.blogs.Where(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;

            //add post
            posts _posts = new posts();
            _posts.blogs_id = blogs_id;
            _posts.posts_title = "Postx";
            _posts.posts_text = "test text x";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";
            context.posts.Add(_posts);

#if NETFRAMEWORK
            DbEntityEntry entityEntry = context.ChangeTracker.Entries().Where(e => e.State == EntityState.Added).FirstOrDefault();
#else
            EntityEntry entityEntry = context.ChangeTracker.Entries().Where(e => e.State == EntityState.Added).FirstOrDefault();
#endif

            string expected = "{ \"posts_id\" : 0, \"blogs_id\" : " + blogs_id + ", \"posts_title\" : \"Postx\", \"posts_text\" : \"test text x\", \"posts_username\" : \"username\", \"posts_email\" : \"username@email.com\" }";
            string actual = ABLoggerSQLEntity.SerializeEntity(entityEntry);
            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void DeserializeEntityToDictionary1()
        {
            int blogs_id = context.blogs.Where(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;

            //add post
            posts _posts = new posts();
            _posts.blogs_id = blogs_id;
            _posts.posts_title = "Postx";
            _posts.posts_text = "test text x";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";
            context.posts.Add(_posts);

#if NETFRAMEWORK
            DbEntityEntry entityEntry = context.ChangeTracker.Entries().Where(e => e.State == EntityState.Added).FirstOrDefault();
#else
            EntityEntry entityEntry = context.ChangeTracker.Entries().Where(e => e.State == EntityState.Added).FirstOrDefault();
#endif

            string serialized = ABLoggerSQLEntity.SerializeEntity(entityEntry);
            string expected = "{\"posts_id\":0,\"blogs_id\":" + blogs_id + ",\"posts_title\":\"Postx\",\"posts_text\":\"test text x\",\"posts_username\":\"username\",\"posts_email\":\"username@email.com\"}";
            Dictionary<string, object> deserialized = ABLoggerSQLEntity.DeserializeEntityToDictionary(serialized).ToDictionary(t => t.Key, t => t.Value);

            Assert.That(deserialized.ContainsKey("posts_id"), Is.EqualTo(true));
            Assert.That(deserialized.ContainsKey("posts_title"), Is.EqualTo(true));
            Assert.That(deserialized.ContainsKey("xxx"), Is.EqualTo(false));

            object value = null;
            deserialized.TryGetValue("posts_title", out value);
            Assert.That(value, Is.EqualTo("Postx"));
        }

        [Test]
        public void DeserializeEntityToDictionary2()
        {
            int posts_id = context.posts.Where(a => a.posts_title == "Post1").FirstOrDefault().posts_id;

            //get logs
            List<LoggerSQL> logs = loggersqlentity.GetLogs(database, "posts", ABLoggerSQLEntity.SerializeWhereId(new Dictionary<string, object>() { { "posts_id", posts_id } })).ToList();

            Assert.That(logs.Count, Is.EqualTo(3));

            Assert.That(logs[0].loggersql_sqlaction, Is.EqualTo(ABLoggerSQL.Action.INSERT.ToString()));
            Assert.That(logs[1].loggersql_sqlaction, Is.EqualTo(ABLoggerSQL.Action.UPDATE.ToString()));
            Assert.That(logs[2].loggersql_sqlaction, Is.EqualTo(ABLoggerSQL.Action.UPDATE.ToString()));

            Assert.That(ABLoggerSQLEntity.DeserializeEntityToDictionary(logs[0].loggersql_freezeentity)["posts_email"].ToString(), Is.EqualTo("u1-sername@email.com"));
            Assert.That(ABLoggerSQLEntity.DeserializeEntityToDictionary(logs[1].loggersql_freezeentity)["posts_email"].ToString(), Is.EqualTo("u2-sername@email.com"));
            Assert.That(ABLoggerSQLEntity.DeserializeEntityToDictionary(logs[2].loggersql_freezeentity)["posts_email"].ToString(), Is.EqualTo("u3-sername@email.com"));

            Assert.That(ABLoggerSQLEntity.DeserializeEntityToDictionary(logs[0].loggersql_freezeentity)["posts_id"], Is.EqualTo(posts_id));
            Assert.That(ABLoggerSQLEntity.DeserializeEntityToDictionary(logs[1].loggersql_freezeentity)["posts_id"], Is.EqualTo(posts_id));
            Assert.That(ABLoggerSQLEntity.DeserializeEntityToDictionary(logs[2].loggersql_freezeentity)["posts_id"], Is.EqualTo(posts_id));

            Assert.That(logs[0].loggersql_table, Is.EqualTo("posts"));
            Assert.That(logs[1].loggersql_table, Is.EqualTo("posts"));
            Assert.That(logs[2].loggersql_table, Is.EqualTo("posts"));
        }

        [Test]
        public void GetEntitiesToLogAndLogEntities1()
        {
            List<ABLoggerSQLEntity.EntitiesToLogCollection> entitesToLog = null;

            //remove tag
            int posts_id = context.posts.Where(a => a.posts_title == "Post1").FirstOrDefault().posts_id;
            int tags_id = context.tags.Where(a => a.tags_name == "Tag2").FirstOrDefault().tags_id;
            context.poststotags.RemoveRange(context.poststotags.Where(a => a.posts_id == posts_id && a.tags_id == tags_id));

            entitesToLog = loggersqlentity.GetEntitiesToLog(context, ABLoggerSQLEntity.EntityStates.ALL, false).ToList();
            try
            {
                context.SaveChanges();
            }
            catch { }
            loggersqlentity.LogEntities(context, entitesToLog.ToArray());

            //get logs
            List<LoggerSQL> logs = loggersqlentity.GetLogs(database, "poststotags", ABLoggerSQLEntity.SerializeWhereId(new Dictionary<string, object>() { { "posts_id", posts_id }, { "tags_id", tags_id } })).ToList();

            Assert.That(logs.Count, Is.EqualTo(2));

            Assert.That(logs[0].loggersql_sqlaction, Is.EqualTo(ABLoggerSQL.Action.INSERT.ToString()));
            Assert.That(logs[1].loggersql_sqlaction, Is.EqualTo(ABLoggerSQL.Action.DELETE.ToString()));
        }


        [Test]
        public void ABLoggerSQLEntityDbContextHelper1()
        {
            posts _posts = null;

            //add post
            _posts = new posts();
            _posts.blogs_id = context.blogs.Where(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _posts.posts_title = "Post2";
            _posts.posts_text = "test text 1";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";
            context.posts.Add(_posts);

            ABLoggerSQLEntity.SaveChangesAndLog(loggersqlentity, context, context.SaveChanges);

            int posts_id = context.posts.Where(a => a.posts_title == "Post2").FirstOrDefault().posts_id;
            List<LoggerSQL> logs = loggersqlentity.GetLogs(database, "posts", ABLoggerSQLEntity.SerializeWhereId(new Dictionary<string, object>() { { "posts_id", posts_id } })).ToList();
            Assert.That(logs.Count, Is.EqualTo(1));

            context.posts.Remove(_posts);

            ABLoggerSQLEntity.SaveChangesAndLog(loggersqlentity, context, context.SaveChanges);

            logs = loggersqlentity.GetLogs(database, "posts", ABLoggerSQLEntity.SerializeWhereId(new Dictionary<string, object>() { { "posts_id", posts_id } })).ToList();
            Assert.That(logs.Count, Is.EqualTo(2));
        }

    }
}
