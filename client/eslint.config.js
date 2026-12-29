import js from '@eslint/js'
import globals from 'globals'
import reactHooks from 'eslint-plugin-react-hooks'
import reactRefresh from 'eslint-plugin-react-refresh'
import tseslint from 'typescript-eslint'
import { defineConfig, globalIgnores } from 'eslint/config'

export default defineConfig([
  globalIgnores(['dist']),
  {
    files: ['**/*.{ts,tsx}'],
    extends: [
      js.configs.recommended,
      tseslint.configs.recommended,
      reactHooks.configs.flat.recommended,
      reactRefresh.configs.vite,
    ],
    languageOptions: {
      globals: globals.browser,
    },
    // NEW (E7, note II): React's escape hatches stay closed - XSS needs one of these to put HTML or code into the page
    rules: {
      'no-restricted-syntax': [
        'error',
        {
          // React's own innerHTML: the string is parsed as HTML, scripts in it can run
          selector: "JSXAttribute[name.name='dangerouslySetInnerHTML']",
          message: 'No dangerouslySetInnerHTML (E7): render text with {value}, React escapes it.',
        },
        {
          // Assigning HTML to an element directly, also through el['innerHTML']
          selector:
            'AssignmentExpression > MemberExpression.left:matches([property.name=/^(inner|outer)HTML$/], [property.value=/^(inner|outer)HTML$/])',
          message: 'No innerHTML/outerHTML assignments (E7): use textContent or React.',
        },
        {
          // Inserts an HTML string next to an element: the same parser as innerHTML
          selector: "CallExpression > MemberExpression.callee[property.name='insertAdjacentHTML']",
          message: 'No insertAdjacentHTML (E7): build elements with React.',
        },
      ],
      // Runs a string as code
      'no-eval': 'error',
      // setTimeout/setInterval with a string: eval in disguise
      'no-implied-eval': 'error',
      // new Function("...") builds a function from a string: eval again
      'no-new-func': 'error',
    },
  },
])
