extern alias efalias;

namespace ufidelitas.lavacar.Migrations
{
    using System.CodeDom.Compiler;
    using IMigrationMetadata = efalias::System.Data.Entity.Migrations.Infrastructure.IMigrationMetadata;
    using System.Resources;

    [GeneratedCode("EntityFramework.Migrations", "6.5.2")]
    public sealed partial class InitialCreate : IMigrationMetadata
    {
        private readonly ResourceManager Resources = new ResourceManager(typeof(InitialCreate));

        string IMigrationMetadata.Id
        {
            get { return "202606252201598_InitialCreate"; }
        }

        string IMigrationMetadata.Source
        {
            get { return null; }
        }

        string IMigrationMetadata.Target
        {
            get { return Resources.GetString("Target"); }
        }
    }
}