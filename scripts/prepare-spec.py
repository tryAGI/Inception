#!/usr/bin/env python3
"""Name Inception's inline decision unions and add its documented extract question."""
import json
import pathlib
import sys

source, destination = map(pathlib.Path, sys.argv[1:])
spec = json.loads(source.read_text())
schemas = spec['components']['schemas']
for model, field, name in [('DecisionRequest', 'questions', 'DecisionQuestion'),
                           ('DecisionResponse', 'answers', 'DecisionAnswer')]:
    value = schemas[model]['properties'][field]['additionalProperties']
    if 'oneOf' not in value or 'discriminator' not in value:
        raise SystemExit(f'Upstream {model}.{field} changed; review decision union normalization')
    if name in schemas:
        raise SystemExit(f'Upstream introduced {name}; review schema normalization')
    schemas[name] = value
    schemas[model]['properties'][field]['additionalProperties'] = {'$ref': '#/components/schemas/' + name}

# Mercury Decide's documented `extract` question is not in the published OpenAPI document yet:
# https://docs.inceptionlabs.ai/capabilities/extract
TEXT = {'type': 'string'}
OFFSET = {'type': 'integer', 'minimum': 0}
PROBABILITY = {'type': 'number', 'minimum': 0, 'maximum': 1}
EXTRACT = {
    'ExtractQuestion': {
        'type': 'object', 'title': 'ExtractQuestion', 'required': ['type'],
        'description': 'Marks exact spans of the source text. Instructions or criteria are required.',
        'properties': {
            'type': {'type': 'string', 'const': 'extract'},
            'instructions': {**TEXT, 'description': 'What to mark, or framing shared by every field in criteria.'},
            'criteria': {'type': 'object', 'additionalProperties': TEXT, 'minProperties': 1, 'maxProperties': 26,
                         'description': 'Field names mapped to descriptions. A token belongs to at most one field.'},
            'source': {**TEXT, 'description': 'String field of an object state to read. Required when state is an object.'},
            'threshold': {**PROBABILITY, 'description': 'Drops spans with a lower confidence. The API default is 0.'},
            'snap_to_words': {'type': 'boolean', 'description': 'Widens spans to whole words. The API default is true.'},
            'debug': {'type': 'boolean', 'description': 'Adds per-token tags and probabilities to the answer.'},
        },
    },
    'ExtractSpan': {
        'type': 'object', 'title': 'ExtractSpan', 'required': ['text', 'start', 'end', 'confidence'],
        'properties': {
            'text': TEXT,
            'start': {**OFFSET, 'description': 'Character offset of the first character in the source.'},
            'end': {**OFFSET, 'description': 'Exclusive character offset of the end.'},
            'confidence': {**PROBABILITY, 'description': "Confidence of the span's least certain token."},
        },
    },
    'ExtractToken': {
        'type': 'object', 'title': 'ExtractToken',
        'properties': {'text': TEXT, 'start': OFFSET, 'end': OFFSET, 'tag': TEXT, 'p': PROBABILITY},
    },
    'ExtractAnswer': {
        'type': 'object', 'title': 'ExtractAnswer', 'required': ['type', 'spans', 'not_stated'],
        'properties': {
            'type': {'type': 'string', 'const': 'extract'},
            'spans': {'type': 'object', 'additionalProperties': {
                'type': 'array', 'items': {'$ref': '#/components/schemas/ExtractSpan'}}},
            'not_stated': {'type': 'object', 'additionalProperties': PROBABILITY,
                           'description': 'Probability, per field, that the text contains nothing for it.'},
            'tokens': {'type': 'array', 'items': {'$ref': '#/components/schemas/ExtractToken'}},
        },
    },
}
for name, schema in EXTRACT.items():
    if name in schemas:
        raise SystemExit(f'Upstream introduced {name}; remove the local extract schemas')
    schemas[name] = schema
for union, member in [('DecisionQuestion', 'ExtractQuestion'), ('DecisionAnswer', 'ExtractAnswer')]:
    if 'extract' in schemas[union]['discriminator']['mapping']:
        raise SystemExit(f'Upstream added extract to {union}; remove the local extract schemas')
    schemas[union]['oneOf'].append({'$ref': '#/components/schemas/' + member})
    schemas[union]['discriminator']['mapping']['extract'] = '#/components/schemas/' + member

destination.write_text(json.dumps(spec, indent=2) + '\n')
