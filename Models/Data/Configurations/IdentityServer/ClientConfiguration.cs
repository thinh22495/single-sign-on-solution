using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class ClientConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.Property(t => t.AbsoluteRefreshTokenLifetime);
            builder.Property(t => t.AccessTokenLifetime);
            builder.Property(t => t.AccessTokenType);
            builder.Property(t => t.AllowAccessTokensViaBrowser);
            builder.Property(t => t.AllowOfflineAccess);
            builder.Property(t => t.AllowPlainTextPkce);
            builder.Property(t => t.AllowRememberConsent);
            builder.Property(t => t.AllowedIdentityTokenSigningAlgorithms).HasMaxLength(100);
            builder.Property(t => t.AlwaysIncludeUserClaimsInIdToken);
            builder.Property(t => t.AlwaysSendClientClaims);
            builder.Property(t => t.AuthorizationCodeLifetime);
            builder.Property(t => t.BackChannelLogoutSessionRequired);
            builder.Property(t => t.BackChannelLogoutUri).HasMaxLength(2000);
            builder.Property(t => t.ClientClaimsPrefix).HasMaxLength(200);
            builder.Property(t => t.ClientId).IsRequired().HasMaxLength(200);
            builder.Property(t => t.ClientName).HasMaxLength(200);
            builder.Property(t => t.ClientUri).HasMaxLength(2000);
            builder.Property(t => t.ConsentLifetime);
            builder.Property(t => t.Created);
            builder.Property(t => t.Description).HasMaxLength(1000);
            builder.Property(t => t.DeviceCodeLifetime);
            builder.Property(t => t.EnableLocalLogin);
            builder.Property(t => t.Enabled);
            builder.Property(t => t.FrontChannelLogoutSessionRequired);
            builder.Property(t => t.FrontChannelLogoutUri).HasMaxLength(2000);
            builder.Property(t => t.IdentityTokenLifetime);
            builder.Property(t => t.IncludeJwtId);
            builder.Property(t => t.LastAccessed);
            builder.Property(t => t.LogoUri).HasMaxLength(2000);
            builder.Property(t => t.NonEditable);
            builder.Property(t => t.PairWiseSubjectSalt).HasMaxLength(200);
            builder.Property(t => t.ProtocolType).IsRequired().HasMaxLength(200);
            builder.Property(t => t.RefreshTokenExpiration);
            builder.Property(t => t.RefreshTokenUsage);
            builder.Property(t => t.RequireClientSecret);
            builder.Property(t => t.RequireConsent);
            builder.Property(t => t.RequirePkce);
            builder.Property(t => t.RequireRequestObject);
            builder.Property(t => t.SlidingRefreshTokenLifetime);
            builder.Property(t => t.UpdateAccessTokenClaimsOnRefresh);
            builder.Property(t => t.Updated);
            builder.Property(t => t.UserCodeType).HasMaxLength(100);
            builder.Property(t => t.UserSsoLifetime);

            builder.ToTable("Clients").HasKey(t => t.Id);
        }
    }
}
