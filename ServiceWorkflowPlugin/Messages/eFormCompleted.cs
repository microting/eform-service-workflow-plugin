// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ServiceWorkflowPlugin.Messages;

public class eFormCompleted(int? caseId, int microtingUId, int checkId, int checkUId, int siteUId)
{
    public int? CaseId { get; protected set; } = caseId;
    public int MicrotingUId { get; protected set; } = microtingUId;

    public int CheckId { get; protected set; } = checkId;

    public int CheckUId { get; protected set; } = checkUId;

    public int SiteUId { get; protected set; } = siteUId;
}