# AllVision API - Setup & Deployment Checklist

## Pre-Development Setup

### Environment
- [ ] Install .NET 10 SDK
- [ ] Install SQL Server or SQL Server Express
- [ ] Install Visual Studio 2026
- [ ] Install git for version control

### Project Setup
- [ ] Clone/Download AllVision project
- [ ] Open AllVision.slnx in Visual Studio
- [ ] Restore NuGet packages
  ```bash
  dotnet restore
  ```
- [ ] Build the solution
  ```bash
  dotnet build
  ```

### Database Setup
- [ ] Update connection string in appsettings.json
  ```json
  "DefaultConnection": "Server=YOUR_SERVER;Database=AllVisionDb;Trusted_Connection=true;"
  ```
- [ ] Create initial migration
  ```bash
  dotnet ef migrations add InitialCreate -p AllVision.Api
  ```
- [ ] Apply migrations to create database
  ```bash
  dotnet ef database update -p AllVision.Api
  ```
- [ ] Verify database created with seed data
  - [ ] SystemUsers table has 6 users
  - [ ] SystemRoles table has 11 roles
  - [ ] SystemObjects table has 10 modules
  - [ ] SystemPermissions table populated

### Verify Initial Data
```sql
SELECT COUNT(*) FROM SystemUsers;        -- Should be 6
SELECT COUNT(*) FROM SystemRoles;        -- Should be 11
SELECT COUNT(*) FROM SystemObjects;      -- Should be 10
SELECT COUNT(*) FROM SystemPermissions;  -- Should be 50+
```

---

## Development Phase

### Code Review
- [ ] Review all controllers for security
- [ ] Check all DTOs have proper validation
- [ ] Verify error handling is comprehensive
- [ ] Ensure logging is properly configured
- [ ] Check database constraints are correct

### Testing
- [ ] Run all endpoints with Swagger UI
- [ ] Test login with each user role
- [ ] Verify permissions are enforced
- [ ] Test password change functionality
- [ ] Verify user blocking works
- [ ] Test role assignment/removal
- [ ] Check audit trail (CreatedBy, LastModifiedBy)

### Local Testing Checklist
- [ ] API starts without errors
- [ ] Swagger UI loads at http://localhost:5000
- [ ] Login endpoint returns valid JWT token
- [ ] Can access protected endpoints with token
- [ ] Token expiration works (after 24 hours)
- [ ] Invalid token is rejected
- [ ] Permission checking works correctly
- [ ] Database is properly seeded

### Integration Testing
- [ ] Test with MAUI frontend
- [ ] Verify token storage in secure storage
- [ ] Test login flow end-to-end
- [ ] Verify permission-based UI hiding
- [ ] Test logout functionality
- [ ] Test session expiration

---

## Pre-Production Preparation

### Security Hardening
- [ ] Generate new JWT secret key (32+ characters)
  ```bash
  # Powershell example
  -join ((1..32) | ForEach-Object { [char][byte](Get-Random -Minimum 33 -Maximum 126) })
  ```
- [ ] Update appsettings.json with new secret
- [ ] Review all API endpoints for SQL injection
- [ ] Enable HTTPS only
- [ ] Configure CORS origins (not AllowAll)
- [ ] Implement rate limiting
- [ ] Add request logging
- [ ] Configure exception handling

### Configuration Management
- [ ] Create separate appsettings.Production.json
- [ ] Store sensitive data in environment variables
- [ ] Configure logging levels (Warning+ in production)
- [ ] Set appropriate JWT expiration (default 24 hours)
- [ ] Update API base URLs

### Database Preparation
- [ ] Backup development database
- [ ] Review all indexes
- [ ] Configure automated backups
- [ ] Set up connection pooling
- [ ] Test backup/restore procedures
- [ ] Update connection string for production DB
- [ ] Create production user account (non-sa)
- [ ] Restrict database user permissions

### Performance Tuning
- [ ] Add database query indexes as needed
- [ ] Configure EF Core query logging
- [ ] Implement caching for permissions
- [ ] Set up monitoring/alerting
- [ ] Load test API
- [ ] Review and optimize slow queries

### Deployment Environment
- [ ] Configure hosting environment (Azure, AWS, On-premises)
- [ ] Set up CI/CD pipeline
- [ ] Configure automatic backups
- [ ] Set up disaster recovery
- [ ] Configure load balancing if needed
- [ ] Set up monitoring dashboard
- [ ] Configure email for alerts

### Documentation
- [ ] Update README.md with production URLs
- [ ] Create API documentation (use Swagger export)
- [ ] Document deployment procedure
- [ ] Create runbook for common issues
- [ ] Document backup/restore procedure
- [ ] Create security policy document
- [ ] Document password policy

### User Management
- [ ] Create production admin account
- [ ] Remove test users (optional)
- [ ] Set up user creation procedure
- [ ] Document password reset procedure
- [ ] Create user onboarding checklist
- [ ] Set up role assignment process
- [ ] Document approval workflows

---

## Production Deployment

### Pre-Deployment
- [ ] Final security audit
- [ ] Database backup created
- [ ] Rollback plan documented
- [ ] All team members notified
- [ ] Maintenance window scheduled
- [ ] Load balancer configured

### Deployment Steps
1. [ ] Deploy API to production server
2. [ ] Run database migrations
3. [ ] Verify all endpoints respond
4. [ ] Test login with admin account
5. [ ] Verify HTTPS is working
6. [ ] Check logs for errors
7. [ ] Verify monitoring/alerts active
8. [ ] Notify stakeholders

### Post-Deployment Verification
- [ ] API is responding to requests
- [ ] Database connections are stable
- [ ] Authentication is working
- [ ] Permissions are enforced
- [ ] All endpoints return correct responses
- [ ] Error logging is active
- [ ] Performance is acceptable
- [ ] Backups are running

### Post-Deployment Monitoring
- [ ] Monitor API logs for errors
- [ ] Check database performance
- [ ] Monitor memory usage
- [ ] Check response times
- [ ] Verify backup jobs running
- [ ] Monitor user logins
- [ ] Check for unauthorized access attempts
- [ ] Review performance metrics

---

## Maintenance & Operations

### Daily
- [ ] Check API error logs
- [ ] Monitor database performance
- [ ] Verify backups completed
- [ ] Check system health indicators

### Weekly
- [ ] Review permission changes
- [ ] Check for blocked users
- [ ] Review user access logs
- [ ] Update dependencies if patches available

### Monthly
- [ ] Review all users and their permissions
- [ ] Archive old logs
- [ ] Update documentation if needed
- [ ] Review and optimize slow queries
- [ ] Test backup/restore procedures
- [ ] Review security logs
- [ ] Update firewall rules if needed

### Quarterly
- [ ] Review and update user permissions matrix
- [ ] Update EF Core and dependencies
- [ ] Security vulnerability scan
- [ ] Load test the system
- [ ] Review and update documentation
- [ ] Update disaster recovery procedures
- [ ] Review compliance requirements

### Annually
- [ ] Security audit
- [ ] Database optimization
- [ ] Capacity planning review
- [ ] Cost optimization review
- [ ] Update security policies
- [ ] Review and update backup strategy
- [ ] Plan for version upgrades

---

## Troubleshooting Guide

### Database Issues
**Problem**: Cannot connect to database
- [ ] Check connection string in appsettings.json
- [ ] Verify SQL Server is running
- [ ] Check firewall rules
- [ ] Check database user permissions
- [ ] Review error log

**Problem**: Migrations fail
```bash
# Remove last migration (if not applied)
dotnet ef migrations remove

# Reset database
dotnet ef database update 0
dotnet ef database update
```

### Authentication Issues
**Problem**: Login fails
- [ ] Check JWT secret key length
- [ ] Verify user exists in database
- [ ] Check if user is blocked
- [ ] Verify password hash is correct
- [ ] Check server time (JWT is time-sensitive)

**Problem**: Token not working
- [ ] Verify token format in Authorization header
- [ ] Check token expiration time
- [ ] Verify secret key matches
- [ ] Check token hasn't been modified
- [ ] Review JWT claims

### Performance Issues
**Problem**: API is slow
- [ ] Check database performance
- [ ] Review slow query logs
- [ ] Check server CPU/Memory
- [ ] Add database indexes if needed
- [ ] Enable response caching
- [ ] Review EF Core query plans

---

## Rollback Procedure

If deployment fails:
1. [ ] Stop the API
2. [ ] Restore database backup
3. [ ] Redeploy previous version
4. [ ] Verify API functionality
5. [ ] Review error logs
6. [ ] Notify stakeholders
7. [ ] Document issue
8. [ ] Plan fix

---

## Contacts & Escalation

| Role | Name | Email | Phone |
|------|------|-------|-------|
| API Lead | - | - | - |
| DBA | - | - | - |
| DevOps | - | - | - |
| Security | - | - | - |

---

## Sign-Off

| Role | Date | Signature |
|------|------|-----------|
| Developer | _____ | __________ |
| QA Lead | _____ | __________ |
| DBA | _____ | __________ |
| Ops Manager | _____ | __________ |

---

## Notes & Additional Information

```
_________________________________________________________________

_________________________________________________________________

_________________________________________________________________
```

---

**Last Updated**: [Date]
**Next Review Date**: [Date]
**Document Version**: 1.0
