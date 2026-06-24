namespace SearchDAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreateTables : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Results",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Rank = c.Int(nullable: false),
                        Title = c.String(nullable: false),
                        Link = c.String(nullable: false),
                        IdWord = c.Int(nullable: false),
                        SearchWord_ID = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.SearchWords", t => t.SearchWord_ID)
                .Index(t => t.SearchWord_ID);
            
            CreateTable(
                "dbo.SearchWords",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        KeyWord = c.String(nullable: false),
                        RiquestTime = c.DateTime(nullable: false),
                        NumberOfRequest = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Results", "SearchWord_ID", "dbo.SearchWords");
            DropIndex("dbo.Results", new[] { "SearchWord_ID" });
            DropTable("dbo.SearchWords");
            DropTable("dbo.Results");
        }
    }
}
