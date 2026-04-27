namespace CrudPessoas.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AjusteEmail : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Pessoas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nome = c.String(nullable: false),
                        Email = c.String(nullable: false, maxLength: 150),
                        DataNascimento = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Email, unique: true);
            
        }
        
        public override void Down()
        {
            DropIndex("dbo.Pessoas", new[] { "Email" });
            DropTable("dbo.Pessoas");
        }
    }
}
