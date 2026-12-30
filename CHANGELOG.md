# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Security

- **Removed AutoMapper** from `Trade360SDK.CustomersApi` and `Trade360SDK.SnapshotApi` (TRD-6227 / CVE-2026-32933 / GHSA-rvv3-g6hj-g44x). DTO→request mapping is now manual via `CustomersApiMapper` / `SnapshotApiMapper`. Packages: CustomersApi **1.3.1**, SnapshotApi **1.4.3**.

### Changed

- **`Market.Status`**: RMQ JSON field is `Status` on calculated market payloads (PRD-1516).

---

## [Release Version 2.5.17]

### [Trade360SDK.Common.Entities - v2.3.17]

#### Added

- **`Bet.PushProbability`**, **`Bet.HalfWinProbability`** and **`Bet.HalfLossProbability`**: optional settlement probabilities on Asian Handicap bets, on feed market updates and snapshot market responses (`GetFixtureMarkets` / `GetEvents`). They give the chance of a push (stake returned), a half win or a half loss. `Bet.Probability` is unchanged.
  - A field with no value is left out of the message and is never sent as `null`. The SDK reads it as `null`.
  - A real value of 0 is sent and reads as `0`. A missing field does not mean 0.
  - When a newer market update for the same bet leaves a field out, the earlier value no longer applies. Clear that field in your stored bet. Updating the stored bet in place (for example with `JsonConvert.PopulateObject`) keeps the old value.
  - At the time of this release, values are sent for pre-match only, for packages that receive probabilities: football markets 3, 64 and 65, American football and basketball market 342, and ice hockey market 3.
- To get these fields, update `Trade360SDK.Common` to 2.3.17: `dotnet add package Trade360SDK.Common --version 2.3.17`.

### Backward Compatibility (v2.5.17)

All changes are backward compatible. Payloads without these fields leave the properties `null`, and `null` values are omitted when a bet is serialized with `System.Text.Json`. Existing `Probability` behavior is unchanged.

---

## [Release Version 2.5.16]

### [Trade360SDK.Common.Entities - v2.3.16]

#### Added

- **`Clock.StoppageTimeSeconds`**: optional announced stoppage time on the livescore clock. Feed updates and snapshot `GetLivescore` / `GetEvents` use the same `Livescore.Scoreboard.Clock`. The field is omitted when null.

### Backward Compatibility (v2.5.16)

Payloads without `Clock.StoppageTimeSeconds` leave the property null. Existing `Status` and `Seconds` behavior is unchanged.

---

## [Release Version 2.5.15]

### [Trade360SDK.Common.Entities - v2.3.15]

#### Added

- **`MarketLeague.Status`**: outright league market messages and `GetOutrightLeagueMarkets` now expose `Markets[].Status` (`MarketStatus`) (TRGN-5114).

### Backward Compatibility (v2.5.15)

All changes are backward compatible. Payloads without `Markets[].Status` leave `MarketLeague.Status` at `NotSet`.

---

## [Release Version 2.5.14]

### [Trade360SDK.Common.Entities - v2.3.14]

#### Added

- **`RefundReasonId`**: optional enum on `BaseBet` for settlement refund messages (TR-23341).

### Backward Compatibility (v2.5.14)

All changes are backward compatible. `RefundReasonId` is optional and remains `null` when absent from the payload.

---

## [Release Version 2.5.13]

### [Trade360SDK.Common.Entities - v2.3.13]

#### Added

- **`MarketStatus.Closed = 4`**: `Markets[].Status` and `ProviderMarkets[].MarketStatus` can be Closed (TRGN-4561).

### Backward Compatibility (v2.5.13)

All changes are backward compatible. Existing `MarketStatus` values `0–3` are unchanged.

---

## [Release Version 2.5.12]

### [Trade360SDK.Common.Entities - v2.3.12]

#### Added

- **`BetStatusId`**: new enum `Open=1`, `Suspended=2`, `Settled=3`, `Closed=4` (no 0) and optional `BaseBet.BetStatusId` on feed and snapshot bet models (TRGN-4441). Legacy `Status` (0–3) is unchanged. Markets may send `Closed=4` while `Status` stays Suspended; settlement sends `BetStatusId=3` beside the existing `Settlement` outcome.

### Backward Compatibility (v2.5.12)

All changes are backward compatible. `BetStatusId` is optional and remains `null` when absent from the payload. Legacy `Status` is unchanged.

---

## [Release Version 2.5.11]

### [Trade360SDK.Common.Entities - v2.3.11]

#### Added

- **`OutrightLeagueCompetitionWrapper.NextFixtureStartTime`**: optional next fixture start time on the league `Competition` node for snapshot `GetOutrightLeagueEvents` and `GetOutrightLeagueMarkets` (TRGN-4310). Previously only deserialized on feed type 40 via `OutrightLeagueMarketCompetitionWrapper`.

### Backward Compatibility (v2.5.11)

All changes are backward compatible. `NextFixtureStartTime` is optional and remains `null` when absent from the payload.

---

## [Release Version 2.5.10]

### [Trade360SDK.Feed - v2.1.1]

#### Changed

- **`NetworkRecoveryInterval`**: default remains **30** seconds when omitted from configuration (TRGN-4200).

### [Trade360SDK.Feed.RabbitMQ - v2.4.1]

#### Changed

- **`NetworkRecoveryInterval`**: allowed range lowered so customers can set **5** seconds (previous effective minimum was 16). Values must be between **5** and **4,294,967** seconds (upper bound keeps recovery delays within RabbitMQ.Client `Task.Delay` limits). Sample may use `5` or `30` (TRGN-4200).

### Backward Compatibility (v2.5.10)

Backward compatible for omitted and `30` configs: the property default remains **30** seconds. Explicit values below **5**, zero, negative, or above **4,294,967** are rejected at validation.
---

## [Release Version 2.5.9]

### [Trade360SDK.Common.Entities - v2.3.10]

#### Added

- **`OutrightLeagueMarketEvent.FixtureName`**: optional fixture name on nested events in OutrightLeagueMarketUpdate (type 40) and OutrightLeagueSettlementUpdate (type 43). Omitted when absent from the payload (TRGN-1739).

### Backward Compatibility (v2.5.9)

All changes are backward compatible. `FixtureName` is optional and remains `null` when absent from the payload.

---

## [Release Version 2.5.8]

### [Trade360SDK.Common.Entities - v2.3.9]

#### Added

- **`HeartbeatUpdate.FeedInterrupted`**: optional feed interruption domains on type-32 heartbeat body. Healthy or absent is an empty `int[]`; interrupted carries domain values such as `[1]` (Markets). Signal only — does not trigger auto-suspend or recovery (TRGN-3934).

### Backward Compatibility (v2.5.8)

All changes are backward compatible. `FeedInterrupted` is optional and defaults to an empty array when absent from the payload.

---

## [Release Version 2.5.7]

### [Trade360SDK.Common.Entities - v2.3.8]

#### Added

- **`MarketPredictionData`**: optional `Volume` on `Market` and `ProviderMarket` (JSON field `PredictionData`).
- **`BetPredictionData`**: optional `Volume`, `Liquidity`, `StartDate`, and `EndDate` on `BaseBet` (JSON field `PredictionData`) (PRD-1516).

### Backward Compatibility (v2.5.7)

All changes are backward compatible. JSON field `PredictionData` is unchanged; market entities ignore extra bet-only fields, and bet entities deserialize all fields as before.

---

## [Release Version 2.5.6]

### [Trade360SDK.Common.Entities - v2.3.7]

#### Added

- **`StatusDescription`**: 13 new MMA/fight-outcome and positional enum values (TRGN-3981) — `Fighter1Disqualification` (60), `Fighter2Disqualification` (61), `Fighter1MajorityDecision` (62), `Fighter2MajorityDecision` (63), `Fighter1UnanimousDecision` (64), `Fighter2UnanimousDecision` (65), `Fighter1Submission` (66), `Fighter2Submission` (67), `Fighter1KoTko` (68), `Fighter2KoTko` (69), `NoContest` (70), `Top` (71), `Bottom` (72).

### Backward Compatibility (v2.5.6)

All changes are backward compatible. New enum values are additive.

---

## [Release Version 2.5.5]

Adds authoritative market-level status on Market and ProviderMarket messages (PRD-1516).

### [Trade360SDK.Common.Entities - v2.3.6]

#### Added

- **`MarketStatus`** enum (`NotSet`, `Open`, `Suspended`, `Settled`) for market-level status values.
- **`Market.Status`**: maps JSON `Status` on RMQ market payloads (1=Open, 2=Suspended, 3=Settled).
- **`ProviderMarket.MarketStatus`**: maps JSON `MarketStatus` on provider market payloads from the feed.

### Backward Compatibility (v2.5.5)

All changes are backward compatible. New properties default to `NotSet` (0) when absent from the payload.

---

## [Release Version 2.5.4]

### [Trade360SDK.Common.Entities - v2.3.5]

#### Added

- **`TransportMessageHeaders`**: optional `MarketId` customer message header (TRGN-3848).

### Backward Compatibility (v2.5.4)

All changes are backward compatible. The new header is optional.

---

## [Unreleased]

### Trade360SDK.Feed

#### Added

- **`RmqConnectionSettings`**: optional **`CustomQueueName`** to consume a fixed queue instead of the default pattern `_{PackageId}_`; **`SslEnabled`** toggles TLS (AMQPS) for the RabbitMQ transport (used by Trade360SDK.Feed.RabbitMQ).

#### Changed

- **`RmqConnectionSettingsValidator`**: validates **`PackageId`** vs **`CustomQueueName`** (for example `PackageId` cannot be negative; `PackageId == 0` requires **`CustomQueueName`**), and effective queue name length using **`RabbitMqFeed.ResolveConsumeQueueName`** / **`RabbitMqFeed.ConsumeQueueNameMaxLength`**.

### Trade360SDK.Feed.RabbitMQ

#### Added

- **`RabbitMqFeed`**: public constants **`StandardAmqpPlainPort`** (5672) and **`StandardAmqpTlsPort`** (5671); static **`ResolveConsumeQueueName`** for the effective consume queue name.
- **`RabbitMqSslConfigurator`**: applies TLS when **`SslEnabled`** is true (`Ssl.Enabled`, **`Ssl.ServerName`** from host).
- Startup logging of resolved queue name, host, virtual host, and SSL flag after a successful connection.
- Connection factory uses trimmed **Host**, **VirtualHost**, **UserName**, and **Password**.
- **`RabbitMqFeedException`** messaging for **`AuthenticationFailureException`** (credentials / virtual host).
- When **`SslEnabled`** is true but **`Port`** is the plain AMQP port (**5672**), or **`SslEnabled`** is false but **`Port`** is the usual TLS port (**5671**), and the failure includes **`BrokerUnreachableException`**, a targeted **`RabbitMqFeedException`** explains the TLS vs plain port mismatch.

---

---

## [Release Version 2.5.3]

### [Trade360SDK.Common.Entities - v2.3.4]

#### Added

- Added `NextFixtureStartTime` to `OutrightLeagueMarketCompetitionWrapper` for `OutrightLeagueMarketUpdate` (message type 40) (TR-22695).

### Backward Compatibility (v2.5.3)

All changes are backward compatible. The new field is optional and scoped to outright league market messages only.

---

## [Release Version 2.5.2]

### [Trade360SDK.Common.Entities - v2.3.3]

#### Fixed

- Made `OutrightLeagueFixture.EndDate` nullable so RMQ payloads with `"EndDate": null` deserialize without `System.Text.Json` errors.

### [Trade360SDK.SnapshotApi - v1.4.2]

#### Fixed

- Made `OutrightLeagueFixtureSnapshotResponse.EndDate` nullable so snapshot payloads with `"EndDate": null` deserialize without `System.Text.Json` errors.

### Backward Compatibility (v2.5.2)

All changes are backward compatible. `EndDate` remains optional and now accepts null values from the API.

---

## [Release Version 2.5.1]

### [Trade360SDK.Common.Entities - v2.3.2]

#### Added

- Added `ShirtColor` and `GoalKeeperShirtColor` object fields to fixture participants (`Primary`, `Number`, `Outline`).
- Added `StartDate` to `OutrightLeagueFixture`.
- Added livescore `StatusDescription` values `46-59`.

### [Trade360SDK.SnapshotApi - v1.4.1]

#### Added

- Added `StartDate` to `OutrightLeagueFixtureSnapshotResponse`.

### Backward Compatibility (v2.5.1)

All changes are backward compatible. New fields are additive and nullable where applicable.

---

## Package Version Summary

| Package | Version | Changes |
|---------|---------|---------|
| Trade360SDK.Feed | 2.0.0 | Breaking changes to IEntityHandler interface |
| Trade360SDK.Feed.RabbitMQ | 2.1.1 | Bug fixes for message acknowledgments in high-throughput scenarios |
| Trade360SDK.Common.Entities | 2.3.0 | Added FixtureName, Season, and enhanced participant fields to outright entities |
| Trade360SDK.SnapshotApi | 1.4.0 | Added FixtureName and Season to outright fixture snapshot responses |
| Trade360SDK.CustomersApi | 1.2.0 | Added Participants metadata API endpoint with filtering and pagination |

---

## [Release Version 2.5.0]

### [Trade360SDK.Common.Entities - v2.3.0]

#### Added

- **Enhanced Outright Fixture Entities**
  - Added `FixtureName` property (nullable string) to `OutrightFixture` for fixture name information
  - Added `Season` property (nullable `IdNamePair`) to `OutrightFixture` for season information

- **Enhanced Outright League Fixture Entities**
  - Added `FixtureName` property (nullable string) to `OutrightLeagueFixture` for fixture name information
  - Added `Season` property (nullable `IdNamePair`) to `OutrightLeagueFixture` for season information

- **Enhanced Outright Fixture Participant Entities**
  - Added `Form` property (nullable string) to `OutrightFixtureParticipant` for recent form (e.g., "WWDLW")
  - Added `Formation` property (nullable string) to `OutrightFixtureParticipant` for tactical formation (e.g., "4-3-3")
  - Added `FixturePlayers` property (nullable `List<FixturePlayer>`) to `OutrightFixtureParticipant` for player lineup information
  - Added `Gender` property (nullable int) to `OutrightFixtureParticipant`
  - Added `AgeCategory` property (nullable int) to `OutrightFixtureParticipant`
  - Added `Type` property (nullable int) to `OutrightFixtureParticipant`

### [Trade360SDK.SnapshotApi - v1.4.0]

#### Added

- **Enhanced Outright Fixture Snapshot Response**
  - Added `FixtureName` property (nullable string) to `OutrightFixtureSnapshotResponse`
  - Added `Season` property (nullable `IdNamePair`) to `OutrightFixtureSnapshotResponse`

- **Enhanced Outright League Fixture Snapshot Response**
  - Added `FixtureName` property (nullable string) to `OutrightLeagueFixtureSnapshotResponse`
  - Added `Season` property (nullable `IdNamePair`) to `OutrightLeagueFixtureSnapshotResponse`

### Backward Compatibility (v2.5.0)

All changes are backward compatible. Existing code will continue to work without modification. The new properties are nullable additions to existing entities, ensuring consistency between feed and snapshot response entities.

---

## [Release Version 2.4.0]

### [Trade360SDK.Common.Entities - v1.5.0]

#### Added

- **Participant Classification Enums**
  - `Gender` enum with values: Men (1), Women (2), Mix (3)
  - `AgeCategory` enum with values: Regular (0), Youth (1), Reserves (2)
  - `ParticipantType` enum with values: Club (1), National (2), Individual (3), Virtual (4), Esports (5), VirtuReal (6), Doubles (7)

### [Trade360SDK.CustomersApi - v1.2.0]

#### Added

- **Participants Metadata API**
  - `GetParticipantsAsync()` - New endpoint to fetch participant information with advanced filtering and pagination
  - `GetParticipantsRequestDto` / `ParticipantFilterDto` - Request DTOs for participant filtering by:
    - Participant IDs (`Ids`)
    - Sport IDs (`SportIds`)
    - Location IDs (`LocationIds`)
    - Participant name (`Name`) - partial match support
    - Gender (`Gender`) - Men, Women, or Mix
    - Age category (`AgeCategory`) - Regular, Youth, or Reserves
    - Participant type (`Type`) - Club, National, Individual, Virtual, Esports, VirtuReal, or Doubles
  - Pagination support with `Page` and `PageSize` parameters
  - `ParticipantInfo` - Response structure for participant data including:
    - Basic information (Id, SportId, LocationId, Name)
    - Classification properties (Gender, AgeCategory, Type) - all nullable
  - `GetParticipantsResponse` - Collection response wrapper with `Data` array and `TotalItems` count

- **Enhanced Sample Application**
  - Added interactive demo for `GetParticipantsAsync()` in customer-api-sample
  - Example usage with multiple filter options
  - Demonstrates pagination parameters

#### API Routes

- Added `/Participants/Get` endpoint to metadata API

### Backward Compatibility (v2.4.0)

All changes are backward compatible. Existing code will continue to work without modification. The new participants endpoint is an additive feature that does not affect existing functionality.

---

## [Release Version 2.3.0]

### [Trade360SDK.Common.Entities - v1.4.0]

#### Added

- **Venue-Related Enums**
  - `CourtSurface` enum with values: Grass, Hard, Clay, ArtificialGrass
  - `VenueAssignment` enum with values: Home, Away, Neutral  
  - `VenueEnvironment` enum with values: Indoors, Outdoors

- **Enhanced Fixture Entities**
  - `FixtureVenue` class with comprehensive venue information:
    - Basic venue details (Id, Name, Capacity, Attendance)
    - Court surface type, environment, and assignment properties
    - Geographic information (Country, State, City) using `IdNamePair`
  - Enhanced `Fixture` entity with new properties:
    - `Venue` property of type `FixtureVenue`
    - `Stage` property of type `IdNamePair` for tournament stage information
    - `Round` property of type `IdNamePair` for tournament round information
  - Enhanced `OutrightFixture` entity with:
    - `Venue` property of type `FixtureVenue`

- **Shared Entities**
  - `IdNamePair` class for consistent ID/Name pair representation across venue-related entities

### [Trade360SDK.SnapshotApi - v1.3.0]

#### Added

- **Venue Support for Outright Fixtures**
  - Added `Venue` property of type `FixtureVenue` to `OutrightFixtureSnapshotResponse` entity
  - Enhanced outright fixture responses to include comprehensive venue information

### [Trade360SDK.CustomersApi - v1.1.0]

#### Added

- **New Metadata API Endpoints**
  - `GetVenuesAsync()` - Retrieve venue information with filtering capabilities
  - `GetCitiesAsync()` - Retrieve city information with filtering capabilities
  - `GetStatesAsync()` - Retrieve state information with filtering capabilities

- **Request DTOs and Filters**
  - `GetVenuesRequestDto` / `VenueFilterDto` - Filter venues by venue IDs, country IDs, state IDs, and city IDs
  - `GetCitiesRequestDto` / `CityFilterDto` - Filter cities by country IDs, state IDs, and city IDs
  - `GetStatesRequestDto` / `StateFilterDto` - Filter states by country IDs and state IDs

- **Response Structures**
  - `GetVenuesResponse` with `Venue` entity containing venue ID, name, and geographic information
  - `GetCitiesResponse` with `City` entity containing city ID, name, country, and state information
  - `GetStatesResponse` with `State` entity containing state ID, name, and country information

- **Enhanced Sample Application**
  - Added menu options for venues, cities, and states metadata APIs
  - Sample implementations demonstrating new API endpoints with JSON serialization

#### API Routes

- Added `/Venues/Get` endpoint to metadata API
- Added `/Cities/Get` endpoint to metadata API  
- Added `/States/Get` endpoint to metadata API

### Backward Compatibility (v2.3.0)

All changes are backward compatible. Existing code will continue to work without modification. The new venue, stage, and round properties are optional additions to existing entities.

## [Release Version 2.2.0]

### [Trade360SDK.Common.Entities - v1.3.0]

#### Added

- **Incident Confirmation Support**
  - `IncidentConfirmation` enum with values: Confirmed, TBD, Cancelled
  - Added `Confirmation` property to `CurrentIncident` entity for incident status tracking

- **Outright League Enhancements**
  - Added `EndDate` property to `OutrightLeagueFixture` entity for tournament end date tracking

### [Trade360SDK.SnapshotApi - v1.2.0]

#### Added

- Enhanced outright fixture entities to support new `EndDate` property for tournament end date tracking

### Backward Compatibility (v2.2.0)

All changes are backward compatible. The new `Confirmation` and `EndDate` properties are optional additions to existing entities.

## [Release Version 2.1.1] - Patch Release

### [Trade360SDK.Feed.RabbitMQ - v2.1.1]

#### Fixed

- Fixed an issue with the RabbitMQFeed where it did not properly handle message acknowledgments, leading to potential message loss in high-throughput scenarios

## [Release Version 2.1.0]

### [Trade360SDK.Feed.RabbitMQ - v2.1.0]

#### Added
- Added message processor registration for `OutrightLeagueSettlementUpdate` to support new outright league settlement messages

### [Trade360SDK.Common.Entities - v1.2.0]

#### Added
- Enhanced outright league support with new entities and message types:
  - `OutrightLeagueSettlementUpdate` message type `[Trade360Entity(43)]` for settlement updates
  - `OutrightLeagueMarket` entity with Id, Name, and Bets properties
  - Added `Markets` property to `OutrightLeagueEvent` entity to support market data

### [Trade360SDK.SnapshotApi - v1.1.0]

#### Added
- New API method for outright league events:
  - `GetOutrightLeagueEvents` method in `ISnapshotPrematchApiClient` interface
  - `GetOutrightLeagueEventsResponse` entity for API responses
  - Support for retrieving outright league events with competition wrapper structure

### [Trade360SDK.Feed - v2.0.0]

#### Added
- New `TransportMessageHeaders` class - Extracts and provides access to RabbitMQ message headers including:
  - `MessageGuid` - Unique identifier for the message
  - `MessageType` - Type of the message being processed  
  - `TimestampInMs` - Message timestamp in milliseconds
  - `MessageSequence` - Sequence number for message ordering (optional)
  - `FixtureId` - Associated fixture identifier (optional)
- Factory method `CreateFromProperties()` for creating `TransportMessageHeaders` from RabbitMQ message properties
- Comprehensive validation for required message header properties
- Support for both string and byte array header values with UTF-8 encoding

#### Changed
- **BREAKING CHANGE**: `IEntityHandler<TType, TFlow>.ProcessAsync()` method signature
  - **Before**: `Task ProcessAsync(MessageHeader? header, TType? entity)`
  - **After**: `Task ProcessAsync(TransportMessageHeaders? transportMessageHeaders, MessageHeader? header, TType? entity)`

### [Trade360SDK.Feed.RabbitMQ - v2.0.0]

#### Changed
- **BREAKING CHANGE**: `IMessageProcessor.ProcessAsync()` method signature  
  - **Before**: `Task ProcessAsync(Type type, MessageHeader? header, string? body)`
  - **After**: `Task ProcessAsync(Type type, TransportMessageHeaders? transportMessageHeaders, MessageHeader? header, string? body)`
- Updated `MessageConsumer` to extract RabbitMQ message headers and pass them through the processing pipeline
- Updated `MessageProcessor` implementation to handle the new `TransportMessageHeaders` parameter

### [Trade360SDK.Common.Entities - v1.1.0]

#### Changed
- **BREAKING CHANGE**: Removed `MessageBrokerTimestamp` property from `MessageHeader` class
  - This timestamp information is now available via `TransportMessageHeaders.TimestampInMs`

#### Fixed
- Improved message processing pipeline to preserve transport-level metadata from RabbitMQ



### Migration Guide

#### For Custom Entity Handlers

If you have implemented custom `IEntityHandler<TType, TFlow>` classes, you need to update the `ProcessAsync` method signature:

```csharp
// Before
public class MyHandler : IEntityHandler<MyEntity, InPlay>
{
    public Task ProcessAsync(MessageHeader? header, MyEntity? entity)
    {
        // Your processing logic
        return Task.CompletedTask;
    }
}

// After  
public class MyHandler : IEntityHandler<MyEntity, InPlay>
{
    public Task ProcessAsync(TransportMessageHeaders? transportMessageHeaders, MessageHeader? header, MyEntity? entity)
    {
        // Access transport headers
        if (transportMessageHeaders != null)
        {
            var messageGuid = transportMessageHeaders.MessageGuid;
            var timestamp = transportMessageHeaders.TimestampInMs; // Replaces header.MessageBrokerTimestamp
            // Use transport metadata as needed
        }
        
        // Your existing processing logic
        return Task.CompletedTask;
    }
}
```

#### For Custom Message Processors

If you have implemented custom `IMessageProcessor` classes, update the `ProcessAsync` method signature:

```csharp
// Before
public Task ProcessAsync(Type type, MessageHeader? header, string? body)
{
    // Your processing logic
    return Task.CompletedTask;
}

// After
public Task ProcessAsync(Type type, TransportMessageHeaders? transportMessageHeaders, MessageHeader? header, string? body)
{
    // Access transport headers
    if (transportMessageHeaders != null)
    {
        var messageType = transportMessageHeaders.MessageType;
        var sequence = transportMessageHeaders.MessageSequence;
        // Use transport metadata as needed
    }
    
    // Your existing processing logic  
    return Task.CompletedTask;
}
```

#### MessageBrokerTimestamp Migration

If you were previously using `MessageHeader.MessageBrokerTimestamp`, replace it with `TransportMessageHeaders.TimestampInMs`:

```csharp
// Before
public Task ProcessAsync(MessageHeader? header, MyEntity? entity)
{
    if (header?.MessageBrokerTimestamp != null)
    {
        var timestamp = header.MessageBrokerTimestamp.Value;
        // Process timestamp
    }
}

// After
public Task ProcessAsync(TransportMessageHeaders? transportMessageHeaders, MessageHeader? header, MyEntity? entity)
{
    if (transportMessageHeaders?.TimestampInMs != null)
    {
        var timestamp = transportMessageHeaders.TimestampInMs;
        // Process timestamp (now as string in milliseconds)
    }
}
```

#### Benefits of This Change

- **Enhanced Observability**: Access to message-level metadata for logging, debugging, and monitoring
- **Message Ordering**: Support for message sequence tracking
- **Correlation**: Message GUID for end-to-end request correlation
- **Temporal Analysis**: Precise message timestamps for performance analysis
- **Fixture Context**: Direct access to fixture IDs where applicable

---

## [v1.0.0] - Initial Release


### Added (v1.0.0)

- Initial SDK implementation with support for:
  - Feed consumption via RabbitMQ
  - Snapshot API client
  - Customers API client
  - Comprehensive entity models
  - Dependency injection extensions
  - Sample applications and handlers

[v1.0.0]: https://github.com/trade360/trade360-dotnet-sdk/releases/tag/v1.0.0
