// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microsoft.EntityFrameworkCore;
using Microting.eForm.Infrastructure;
using Microting.EformAngularFrontendBase.Infrastructure.Data;
using Microting.eFormWorkflowBase.Helpers;
using Microting.eFormWorkflowBase.Infrastructure.Data.Entities;
using Microting.eFormWorkflowBase.Messages;

namespace ServiceWorkflowPlugin.Handlers;

using System.Threading.Tasks;
using Infrastructure.Helpers;
using Microting.eForm.Infrastructure.Data.Entities;
using Microting.eFormWorkflowBase.Infrastructure.Data;
using Rebus.Handlers;

public class EFormEmailHandler : IHandleMessages<QueueEformEmail>
{
    private readonly eFormCore.Core _sdkCore;
    private readonly WorkflowPnDbContext _dbContext;
    private readonly BaseDbContext _baseDbContext;
    private readonly EmailHelper _emailHelper;

    public EFormEmailHandler(eFormCore.Core sdkCore, DbContextHelper dbContextHelper, BaseDbContext baseDbContext, EmailHelper emailHelper)
    {
        _dbContext = dbContextHelper.GetDbContext();
        _sdkCore = sdkCore;
        _baseDbContext = baseDbContext;
        _emailHelper = emailHelper;
    }

    public async Task Handle(QueueEformEmail message)
    {
        WorkflowCase workflowCase = await _dbContext.WorkflowCases.SingleOrDefaultAsync(x => x.Id == message.CaseId);
        await using MicrotingDbContext sdkDbContext = _sdkCore.DbContextHelper.GetDbContext();
        Microting.eForm.Infrastructure.Data.Entities.Case _case = await
            sdkDbContext.Cases.SingleOrDefaultAsync(x => x.MicrotingCheckUid == workflowCase.CheckMicrotingUid);
        Site createdBySite = await sdkDbContext.Sites.SingleOrDefaultAsync(x => x.Id == _case.SiteId);

        await _emailHelper.GenerateReportAndSendEmail(createdBySite.LanguageId, createdBySite.Name, workflowCase);

        if (!string.IsNullOrEmpty(workflowCase.SolvedBy))
        {
            Site site = await sdkDbContext.Sites.SingleOrDefaultAsync(x =>
                x.Name == workflowCase.SolvedBy);

            if (workflowCase.SolvedBy != createdBySite.Name)
            {
                await _emailHelper.GenerateReportAndSendEmail(site.LanguageId, site.Name.Replace(" ", ""), workflowCase);
            }
        }
    }
}