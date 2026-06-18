Feature: MicrosoftExtensionsDI Issue1118
  Behavior derived from hidden oracle test class Issue1118Tests (MicrosoftExtensionsDI/Issue1118Tests).

  @hidden-test:MicrosoftExtensionsDI/Issue1118Tests.Publishing_BaseEvent_Should_Call_BaseEventHandler_Once @issue1118
  Scenario: publishing base event should call base event handler once
    When I execute this scenario

  @hidden-test:MicrosoftExtensionsDI/Issue1118Tests.Publishing_DerivedEvent_Should_Call_BaseEventHandler_ExactlyOnce @issue1118
  Scenario: publishing derived event should call base event handler exactly once
    When I execute this scenario

  @hidden-test:MicrosoftExtensionsDI/Issue1118Tests.Publishing_DerivedEvent_Should_Call_DerivedEventHandler_Once @issue1118
  Scenario: publishing derived event should call derived event handler once
    When I execute this scenario

