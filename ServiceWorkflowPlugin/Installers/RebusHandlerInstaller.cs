// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.


using Microting.eFormWorkflowBase.Messages;

namespace ServiceWorkflowPlugin.Installers;

using Castle.MicroKernel.Registration;
using Castle.MicroKernel.SubSystems.Configuration;
using Castle.Windsor;
using Handlers;
using Messages;
using Rebus.Handlers;

public class RebusHandlerInstaller : IWindsorInstaller
{
    public void Install(IWindsorContainer container, IConfigurationStore store)
    {
        container.Register(Component.For<IHandleMessages<QueueEformEmail>>().ImplementedBy<EFormEmailHandler>().LifestyleTransient());
        container.Register(Component.For<IHandleMessages<eFormCompleted>>().ImplementedBy<EFormCompletedHandler>().LifestyleTransient());
    }
}